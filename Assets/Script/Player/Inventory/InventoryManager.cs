using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Script quản lý toàn bộ túi đồ (Inventory) và bảng thông tin nhân vật (InfoPlayer)
public class InventoryManager : MonoBehaviour, IDataSaveGame
{
    private bool menuActive;                  // Trạng thái túi đồ đang mở hay đóng
    private bool infoActive;                  // Trạng thái bảng thông tin nhân vật đang mở hay đóng
    public GameObject inventory;              // Panel giao diện túi đồ
    public GameObject InfoPlayer;             // Panel giao diện thông tin nhân vật
    public GameObject inventorySlot;          // Object cha chứa các ô vật phẩm (Grid)
    public int inventorySize = 40;            // Tổng số ô trong túi đồ
    public InventorySlot prefabSlot;          // Prefab của 1 ô vật phẩm
    public List<InventorySlot> listOfUIItems = new List<InventorySlot>(); // Danh sách 40 ô trên UI
    private PlayerController playerController;

    public void Awake()
    {
        playerController = gameObject.GetComponentInParent<PlayerController>();
        initInventory();
    }

    private void Start()
    {
        PrePareData();
        setDataInfoPlayer();
    }

    // Kiểm tra xem túi đồ có đang mở không (dùng cho PlayerController khi nhấn ESC)
    public bool IsInventoryOpen()
    {
        return menuActive;
    }

    // Đóng túi đồ an toàn, đồng thời bỏ chọn ô và đóng bảng mô tả vật phẩm nếu đang mở
    public void CloseInventory()
    {
        Time.timeScale = 1;
        if (inventory != null)
        {
            inventory.SetActive(false);
        }
        menuActive = false;

        // Dọn dẹp khung chọn và bảng mô tả chi tiết đang mở dở
        ResetSelectItems();
        InventoryDescription openDesc = GetComponentInChildren<InventoryDescription>();
        if (openDesc != null)
        {
            Destroy(openDesc.gameObject);
        }
    }

    // Bỏ chọn toàn bộ các ô trong túi đồ
    internal void ResetSelectItems()
    {
        foreach (var item in listOfUIItems)
        {
            item.DeSelect();
        }
    }

    // Sinh ra sẵn 40 ô vật phẩm trong túi đồ
    public void initInventory()
    {
        if (inventorySize <= 0 || prefabSlot == null || inventorySlot == null)
        {
            return;
        }

        for (int i = 0; i < inventorySize; i++)
        {
            InventorySlot slot = Instantiate(prefabSlot, Vector3.zero, Quaternion.identity);
            slot.slotIndex = i; // Lưu vị trí ô để đồng bộ chính xác với playerModel.itemToBag
            slot.pointClickEvent += handleOnclickItem;
            listOfUIItems.Add(slot);
            slot.transform.SetParent(inventorySlot.transform, false);
        }
    }

    // Xử lý khi người chơi click chuột trái vào 1 ô trong túi đồ
    private void handleOnclickItem(InventorySlot data)
    {
        int index = listOfUIItems.IndexOf(data);
        if (index == -1)
        {
            return;
        }

        ResetSelectItems();
        if (listOfUIItems[index].isEmpty)
        {
            return;
        }

        listOfUIItems[index].select();
    }

    public void PrePareData()
    {
    }

    // Đóng bảng mô tả vật phẩm (nếu có)
    public void CloseDetailUI()
    {
        GameObject go = GameObject.Find("InventoryDescription");
        if (go != null)
        {
            go.SetActive(false);
        }
    }

    // Thêm vật phẩm vào túi đồ. Trả về true nếu thêm thành công, false nếu túi đã đầy
    public bool AddItem(ItemModel item, int quantity)
    {
        if (item == null || quantity <= 0)
        {
            return false;
        }

        bool isAdded;
        if (item.IsStackable == false)
        {
            isAdded = AddItemToFirstFreeSlot(item, quantity);
        }
        else
        {
            isAdded = AddStackableItem(item, quantity);
        }

        if (isAdded)
        {
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX("player take item");
            }
        }
        else if (playerController != null)
        {
            playerController.TextCT("Túi đồ đã đầy!", Color.yellow);
        }

        return isAdded;
    }

    // Kiểm tra xem toàn bộ túi đồ đã hết ô trống chưa
    private bool InventoryFull()
    {
        for (int i = 0; i < listOfUIItems.Count; i++)
        {
            if (listOfUIItems[i].isEmpty)
            {
                return false;
            }
        }
        return true;
    }

    // Tìm ô trống đầu tiên trong túi và đặt vật phẩm vào
    private bool AddItemToFirstFreeSlot(ItemModel item, int quantity)
    {
        for (int i = 0; i < listOfUIItems.Count; i++)
        {
            if (listOfUIItems[i].isEmpty)
            {
                listOfUIItems[i].AddItem(item, quantity);
                if (playerController != null)
                {
                    playerController.playerModel.ChangItemInBag(i, new ItemBag(item, quantity, false));
                }
                return true;
            }
        }
        return false;
    }

    // Thêm vật phẩm có thể cộng dồn (vd: bình HP, vàng, đá quý...)
    private bool AddStackableItem(ItemModel item, int quantity)
    {
        int remaining = quantity;

        // Bước 1: Cộng dồn vào các ô đã có sẵn cùng loại vật phẩm và chưa đầy
        for (int i = 0; i < listOfUIItems.Count; i++)
        {
            if (!listOfUIItems[i].isEmpty && listOfUIItems[i].itemModel != null && listOfUIItems[i].itemModel.ID == item.ID)
            {
                int maxStack = listOfUIItems[i].itemModel.MaxStackSize;
                if (maxStack <= 0)
                {
                    maxStack = 99;
                }

                int spaceLeft = maxStack - listOfUIItems[i].quantity;
                if (spaceLeft <= 0)
                {
                    continue;
                }

                if (remaining > spaceLeft)
                {
                    // Đổ đầy ô này rồi giữ phần dư bỏ sang ô tiếp theo
                    listOfUIItems[i].ChangeQuantity(maxStack);
                    remaining -= spaceLeft;
                }
                else
                {
                    // Cộng hết phần còn lại vào ô này là hoàn tất
                    int newTotal = listOfUIItems[i].quantity + remaining;
                    listOfUIItems[i].ChangeQuantity(newTotal);
                    return true;
                }
            }
        }

        // Bước 2: Nếu vẫn còn dư thì bỏ vào ô trống mới
        if (remaining > 0)
        {
            return AddItemToFirstFreeSlot(item, remaining);
        }

        return true;
    }

    // Bật/tắt bảng thông tin nhân vật (gọi từ Input System)
    void OnOpenInfoPlayer()
    {
        // Không mở bảng thông tin khi màn hình Pause/EndScreen đang hiện
        if (EndScreenManager.Instance != null)
        {
            return;
        }

        setDataInfoPlayer();
        infoActive = !infoActive;
        if (InfoPlayer != null)
        {
            InfoPlayer.SetActive(infoActive);
        }
    }

    // Tháo trang bị ở vị trí pos (0: Mũ, 1: Áo, 2: Giày, 3: Kiếm) đưa về lại túi đồ
    public bool DropItemToBody(int pos)
    {
        if (playerController == null || playerController.playerModel == null)
        {
            return false;
        }

        if (pos < 0 || pos >= playerController.playerModel.itemBody.Count)
        {
            return false;
        }

        ItemModel item = playerController.playerModel.itemBody[pos];

        // Nếu ô trang bị đang trống thì không làm gì
        if (item == null || item.ID == 0)
        {
            return false;
        }

        // Nếu túi đồ đã đầy thì không cho tháo để tránh bị mất đồ
        if (InventoryFull())
        {
            playerController.TextCT("Túi đồ đã đầy!", Color.yellow);
            return false;
        }

        AddItem(item, 1);
        playerController.subPowerItem(item);

        if (InfoPlayer != null)
        {
            InfoPlayerController info = InfoPlayer.GetComponent<InfoPlayerController>();
            if (info != null)
            {
                info.setIndexValue(playerController);
            }
        }

        return true;
    }

    // Cập nhật lại toàn bộ icon trang bị và chỉ số lên bảng InfoPlayer
    public void setDataInfoPlayer()
    {
        if (InfoPlayer == null || playerController == null || playerController.playerModel == null)
        {
            return;
        }

        InfoPlayerController info = InfoPlayer.GetComponent<InfoPlayerController>();
        if (info == null)
        {
            return;
        }

        // Duyệt 4 ô trang bị trên người để hiện hoặc ẩn icon tương ứng
        for (int i = 0; i < playerController.playerModel.itemBody.Count; i++)
        {
            ItemModel item = playerController.playerModel.itemBody[i];
            if (item != null && item.ID != 0 && item.ItemImage != null)
            {
                info.setIconBody(i + 1, item.ItemImage);
            }
            else
            {
                info.setIconBody(i + 1, null);
            }
        }

        info.setIndexValue(playerController);
    }

    // Bật/tắt túi đồ (gọi từ Input System)
    void OnOpenInventory()
    {
        // Không mở/đóng túi đồ khi màn hình Pause/EndScreen đang hiện
        if (EndScreenManager.Instance != null)
        {
            return;
        }

        if (menuActive)
        {
            CloseInventory();
        }
        else
        {
            Time.timeScale = 0;
            if (inventory != null)
            {
                inventory.SetActive(true);
            }
            menuActive = true;
        }
    }

    // Tải lại các vật phẩm đã lưu vào đúng từng ô túi đồ (ô nào trống thì xóa sạch giao diện)
    public void LoadData(GameData gameData)
    {
        if (gameData == null || gameData.player == null || gameData.player.itemToBag == null)
        {
            return;
        }

        for (int i = 0; i < listOfUIItems.Count; i++)
        {
            if (i < gameData.player.itemToBag.Count)
            {
                ItemBag savedSlot = gameData.player.itemToBag[i];
                if (savedSlot != null && !savedSlot.isEmpty && savedSlot.itemModel != null && savedSlot.itemModel.ID != 0)
                {
                    listOfUIItems[i].AddItem(savedSlot.itemModel, savedSlot.quantity);
                }
                else
                {
                    // Ô này trống trong file save (hoặc vừa New Game) -> xóa sạch icon cũ nếu có
                    listOfUIItems[i].ClearSlotUI();
                }
            }
            else
            {
                listOfUIItems[i].ClearSlotUI();
            }
        }

        // Đồng bộ lại bảng thông tin nhân vật sau khi load xong
        if (playerController != null)
        {
            playerController.playerModel = gameData.player;
            setDataInfoPlayer();
        }
    }

    public void SaveData(ref GameData gameData)
    {
        // Dữ liệu túi đồ đã được đồng bộ trực tiếp vào playerController.playerModel.itemToBag mỗi khi thay đổi
    }
}
