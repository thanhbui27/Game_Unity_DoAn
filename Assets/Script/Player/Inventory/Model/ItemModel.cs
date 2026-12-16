using UnityEngine;

// Lớp dữ liệu mô tả thông tin của một vật phẩm (bình máu, trang bị, chìa khóa, vàng...)
[System.Serializable]
public class ItemModel
{
    public bool IsStackable;    // Có thể cộng dồn nhiều cái trong 1 ô túi đồ hay không
    public int ID;              // Mã định danh duy nhất của vật phẩm (vd: 2 = Bình HP, 10..26 = Trang bị, 90 = Chìa khóa)
    public int MaxStackSize;    // Số lượng tối đa trong 1 ô nếu cộng dồn được
    public string Name;         // Tên vật phẩm hiển thị cho người chơi

    // Các chỉ số cộng thêm khi sử dụng hoặc mặc trang bị
    public int HP;              // Máu hồi / máu tối đa cộng thêm
    public int Mana;            // Mana cộng thêm
    public int Armor;           // Giáp cộng thêm
    public int dame;            // Sát thương cộng thêm
    public int Speed;           // Tốc độ cộng thêm (sẽ chia cho 10f khi mặc giày)

    // Loại trang bị: 1 = Mũ, 2 = Áo, 3 = Giày, 4 = Kiếm, 10 = Chìa khóa
    public int type;

    public string Description;  // Mô tả chi tiết vật phẩm
    public Sprite ItemImage;    // Hình ảnh icon của vật phẩm
}
