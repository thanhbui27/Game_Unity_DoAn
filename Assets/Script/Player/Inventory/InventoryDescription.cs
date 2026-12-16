using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Script hiển thị bảng mô tả chi tiết vật phẩm (hình ảnh, tên, mô tả) khi bấm nút "Chi tiết" trong túi đồ
public class InventoryDescription : MonoBehaviour
{
    public Image image;
    public new TMP_Text name; // Dùng từ khóa 'new' để tránh cảnh báo trùng tên với Object.name
    public TMP_Text description;

    // Gán hình ảnh, tên và mô tả lên giao diện (kiểm tra null riêng từng phần để tránh lỗi)
    public void ShowInfoItem(Sprite itemImage, string itemName, string itemDescription)
    {
        if (this.image != null && itemImage != null)
        {
            this.image.sprite = itemImage;
        }

        if (this.name != null)
        {
            if (itemName != null)
            {
                this.name.text = itemName;
            }
            else
            {
                this.name.text = "";
            }
        }

        if (this.description != null)
        {
            if (itemDescription != null)
            {
                this.description.text = itemDescription;
            }
            else
            {
                this.description.text = "";
            }
        }
    }

    // Nút đóng bảng mô tả vật phẩm
    public void close()
    {
        Destroy(gameObject);
    }
}
