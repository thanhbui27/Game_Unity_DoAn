using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Script quản lý bảng thông tin nhân vật: hiển thị 4 ô trang bị đang mặc và các chỉ số HP, Giáp, Tốc độ, Sát thương
public class InfoPlayerController : MonoBehaviour
{
    // 4 ô hình ảnh trang bị trên người: Mũ, Áo/Quần, Giày, Vũ khí
    public Image ItemMu;
    public Image ItemQU;
    public Image ItemGI;
    public Image ItemVK;

    // Các chữ hiển thị chỉ số nhân vật
    public TMP_Text _hp;
    public TMP_Text _mp;
    public TMP_Text _armor;
    public TMP_Text _speed;
    public TMP_Text _attack;

    private InventoryManager _inventoryMG;
    public int indexTypeItem;

    private void Start()
    {
        _inventoryMG = gameObject.GetComponentInParent<InventoryManager>();
    }

    // Lấy InventoryManager an toàn (phòng trường hợp bảng InfoPlayer đang ẩn nên chưa chạy Start)
    private InventoryManager GetInventoryManager()
    {
        if (_inventoryMG == null)
        {
            _inventoryMG = gameObject.GetComponentInParent<InventoryManager>();
        }
        return _inventoryMG;
    }

    // Hiển thị hoặc ẩn hình ảnh trang bị ở vị trí pos (1: Mũ, 2: Áo, 3: Giày, 4: Vũ khí)
    public void setIconBody(int pos, Sprite img)
    {
        switch (pos)
        {
            case 1:
                if (img != null)
                {
                    ItemMu.enabled = true;
                    ItemMu.sprite = img;
                }
                else
                {
                    ItemMu.enabled = false;
                    ItemMu.sprite = null;
                }
                break;
            case 2:
                if (img != null)
                {
                    ItemQU.enabled = true;
                    ItemQU.sprite = img;
                }
                else
                {
                    ItemQU.enabled = false;
                    ItemQU.sprite = null;
                }
                break;
            case 3:
                if (img != null)
                {
                    ItemGI.enabled = true;
                    ItemGI.sprite = img;
                }
                else
                {
                    ItemGI.enabled = false;
                    ItemGI.sprite = null;
                }
                break;
            case 4:
                if (img != null)
                {
                    ItemVK.enabled = true;
                    ItemVK.sprite = img;
                }
                else
                {
                    ItemVK.enabled = false;
                    ItemVK.sprite = null;
                }
                break;
            default:
                break;
        }
    }

    // Nút tháo Mũ (chỉ ẩn icon khi tháo về túi thành công)
    public void removeItemMu()
    {
        InventoryManager manager = GetInventoryManager();
        if (manager != null && manager.DropItemToBody(0))
        {
            ItemMu.enabled = false;
            ItemMu.sprite = null;
        }
    }

    // Nút tháo Áo (chỉ ẩn icon khi tháo về túi thành công)
    public void removeItemAo()
    {
        InventoryManager manager = GetInventoryManager();
        if (manager != null && manager.DropItemToBody(1))
        {
            ItemQU.enabled = false;
            ItemQU.sprite = null;
        }
    }

    // Nút tháo Giày (chỉ ẩn icon khi tháo về túi thành công)
    public void removeItemGiay()
    {
        InventoryManager manager = GetInventoryManager();
        if (manager != null && manager.DropItemToBody(2))
        {
            ItemGI.enabled = false;
            ItemGI.sprite = null;
        }
    }

    // Nút tháo Vũ khí (chỉ ẩn icon khi tháo về túi thành công)
    public void removeItemVK()
    {
        InventoryManager manager = GetInventoryManager();
        if (manager != null && manager.DropItemToBody(3))
        {
            ItemVK.enabled = false;
            ItemVK.sprite = null;
        }
    }

    // Cập nhật chữ hiển thị các chỉ số hiện tại của nhân vật
    public void setIndexValue(PlayerController pl)
    {
        if (pl == null || pl.playerModel == null)
        {
            return;
        }

        _hp.text = Mathf.Round(pl.playerModel._health) + " / " + pl.playerModel._maxHP;
        _mp.text = "1";
        _armor.text = pl.playerModel._armor.ToString();
        _attack.text = pl.playerModel._dame.ToString();
        // Làm tròn tốc độ đến 1 chữ số thập phân cho dễ nhìn
        _speed.text = (Mathf.Round(pl.playerModel._speed * 10f) / 10f).ToString();
    }
}
