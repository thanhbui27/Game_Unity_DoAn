using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Script quản lý từng ô vật phẩm trong túi đồ: hiển thị icon, số lượng, dùng đồ, xem chi tiết, xóa đồ
public class InventorySlot : MonoBehaviour
{
    public int quantity { get; set; }     // Số lượng vật phẩm trong ô này
    public bool isEmpty = true;           // Ô này đang trống hay đang chứa đồ
    public ItemModel itemModel;           // Thông tin vật phẩm nằm trong ô

    // Vị trí của ô này trong túi đồ (0..39), do InventoryManager gán lúc khởi tạo
    [HideInInspector]
    public int slotIndex = -1;

    [SerializeField]
    private TMP_Text quantitytex;         // Chữ hiển thị số lượng

    [SerializeField]
    private Image image;                  // Ảnh icon vật phẩm

    [SerializeField]
    private Image borderImage;            // Viền sáng lên khi người chơi bấm chọn ô này

    [SerializeField]
    private GameObject panelSelectOption; // Bảng nút chọn (Dùng / Chi tiết / Xóa)

    [SerializeField]
    private GameObject inventoryDescription; // Prefab bảng xem mô tả chi tiết vật phẩm

    // Sự kiện khi người chơi click chuột trái hoặc chuột phải vào ô
    public Action<InventorySlot> pointClickEvent, pointClickRight;

    private GameObject player;

    private void Start()
    {
        player = GameObject.Find("Player");
    }

    // Tìm PlayerController an toàn (phòng trường hợp slot mới tạo chưa chạy Start)
    private PlayerController GetPlayerController()
    {
        if (player == null)
        {
            player = GameObject.Find("Player");
        }
        if (player == null)
        {
            return null;
        }
        return player.GetComponent<PlayerController>();
    }

    // Đưa vật phẩm vào ô và hiển thị hình ảnh + số lượng lên giao diện
    public void AddItem(ItemModel item, int quantity)
    {
        this.itemModel = item;
        this.quantity = quantity;
        this.quantitytex.enabled = true;
        this.quantitytex.text = quantity.ToString();
        this.image.sprite = item.ItemImage;
        this.image.enabled = true;
        isEmpty = false;
    }

    // Mở bảng mô tả chi tiết vật phẩm (được gắn vào nút Chi tiết trong Prefab)
    public void OpenDetailUI()
    {
        if (isEmpty || itemModel == null || inventoryDescription == null)
        {
            return;
        }

        GameObject inventory = GameObject.Find("InventoryCanvas");
        if (inventory == null)
        {
            return;
        }

        // Xóa bảng mô tả cũ nếu đang mở để tránh bị hiện chồng nhiều bảng lên nhau
        InventoryDescription oldDesc = inventory.GetComponentInChildren<InventoryDescription>();
        if (oldDesc != null)
        {
            Destroy(oldDesc.gameObject);
        }

        GameObject ivtrDs = Instantiate(inventoryDescription);
        InventoryDescription ids = ivtrDs.GetComponent<InventoryDescription>();
        if (ids != null)
        {
            ids.ShowInfoItem(this.itemModel.ItemImage, this.itemModel.Name, this.itemModel.Description);
        }

        ivtrDs.transform.SetParent(inventory.transform, false);
        ivtrDs.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    // Sử dụng vật phẩm trong ô này (được gắn vào nút Dùng trong Prefab)
    public void useItem()
    {
        if (isEmpty || itemModel == null)
        {
            return;
        }

        PlayerController pl = GetPlayerController();
        if (pl == null)
        {
            return;
        }

        int id = this.itemModel.ID;

        // Nhóm 1: Bình hồi máu (ID 2 hoặc 3)
        if (id == 2 || id == 3)
        {
            // Chỉ trừ bình máu nếu nhân vật thực sự hồi được máu (khi HP chưa đầy)
            if (pl.RestoreHP(this.itemModel.HP))
            {
                this.ChangeQuantity(this.quantity - 1);
            }
            return;
        }

        // Nhóm 2: Các trang bị có thể mặc lên người (Mũ, Áo, Giày, Kiếm có ID từ 10 đến 26)
        if (id >= 10 && id <= 26)
        {
            EquipItem(pl);
            return;
        }

        // Nhóm 3: Các vật phẩm còn lại (Vàng, Đá quý, Chìa khóa...) không dùng trực tiếp trong túi
        pl.TextCT("Không thể sử dụng vật phẩm này", Color.yellow);
    }

    // Mặc trang bị mới lên người; nếu đang mặc món cũ cùng loại thì tự trả món cũ về túi đồ
    private void EquipItem(PlayerController pl)
    {
        ItemModel newItem = this.itemModel;
        InventoryManager manager = GetComponentInParent<InventoryManager>();

        // Kiểm tra xem trên người đang mặc món cũ cùng loại hay chưa (type 1..4 -> index 0..3)
        ItemModel oldItem = null;
        int bodyIndex = newItem.type - 1;
        if (bodyIndex >= 0 && bodyIndex < pl.playerModel.itemBody.Count)
        {
            ItemModel currentEquipped = pl.playerModel.itemBody[bodyIndex];
            if (currentEquipped != null && currentEquipped.ID != 0)
            {
                oldItem = currentEquipped;
            }
        }

        // Lấy món đồ mới ra khỏi ô túi trước (giúp tạo sẵn 1 ô trống cho món đồ cũ quay về)
        this.ChangeQuantity(this.quantity - 1);

        // Nếu có món đồ cũ đang mặc thì trừ chỉ số cũ và cất đồ cũ lại vào túi
        if (oldItem != null)
        {
            pl.subPowerItem(oldItem);
            if (manager != null)
            {
                manager.AddItem(oldItem, 1);
            }
        }

        // Mặc món đồ mới lên người và cập nhật lại bảng thông tin nhân vật
        pl.getPowerItem(newItem);
        if (manager != null)
        {
            manager.setDataInfoPlayer();
        }
    }

    // Xóa hình ảnh vật phẩm trên giao diện ô này (dùng khi load dữ liệu trống hoặc reset túi đồ)
    public void ClearSlotUI()
    {
        borderImage.enabled = false;
        panelSelectOption.SetActive(false);
        isEmpty = true;
        quantity = 0;
        itemModel = null;
        quantitytex.enabled = false;
        image.enabled = false;
        image.sprite = null;
    }

    // Xóa sạch vật phẩm khỏi ô này và cập nhật vào dữ liệu túi đồ (được gắn vào nút Xóa trong Prefab)
    public void ResetData()
    {
        PlayerController pl = GetPlayerController();
        if (pl != null && pl.playerModel != null && slotIndex >= 0)
        {
            pl.playerModel.ChangItemInBag(slotIndex, new ItemBag(new ItemModel(), 0, true));
        }

        ClearSlotUI();
    }

    // Bật viền sáng và bảng nút chọn khi người chơi chọn ô này
    public void select()
    {
        borderImage.enabled = true;
        panelSelectOption.SetActive(true);
    }

    // Tắt viền sáng và bảng nút chọn
    public void DeSelect()
    {
        borderImage.enabled = false;
        panelSelectOption.SetActive(false);
    }

    // Cập nhật số lượng vật phẩm của ô này và lưu đồng bộ vào dữ liệu túi đồ
    public void ChangeQuantity(int newQuantity)
    {
        if (newQuantity < 1)
        {
            ResetData();
            return;
        }

        this.quantity = newQuantity;
        this.quantitytex.text = newQuantity.ToString();

        PlayerController pl = GetPlayerController();
        if (pl != null && pl.playerModel != null && slotIndex >= 0 && itemModel != null)
        {
            pl.playerModel.ChangItemInBag(slotIndex, new ItemBag(itemModel, newQuantity, false));
        }
    }

    // Nhận sự kiện click chuột trên ô vật phẩm (gắn qua EventTrigger trong Prefab)
    public void OnClickPointer(BaseEventData data)
    {
        PointerEventData p = data as PointerEventData;
        if (p == null)
        {
            return;
        }

        // Kiểm tra khác null trước khi gọi Invoke để tránh lỗi khi chưa có hàm lắng nghe
        if (p.button == PointerEventData.InputButton.Right)
        {
            if (pointClickRight != null)
            {
                pointClickRight.Invoke(this);
            }
        }
        else
        {
            if (pointClickEvent != null)
            {
                pointClickEvent.Invoke(this);
            }
        }
    }
}
