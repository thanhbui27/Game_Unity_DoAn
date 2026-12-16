using System.Collections.Generic;

// Lớp lưu trữ toàn bộ chỉ số, trang bị trên người và túi đồ của người chơi
[System.Serializable]
public class PlayerModel
{
    private bool isPlayer = true;

    public float _speed = 1.2f; // Tốc độ di chuyển
    public bool _isLive = true; // Trạng thái còn sống hay đã chết
    public int _maxHP;          // Máu tối đa
    public float _health;       // Máu hiện tại
    public int _level = 1;      // Cấp độ nhân vật
    public int _armor = 1;      // Giáp (giảm sát thương nhận vào)
    public float _dame;         // Sát thương tấn công
    public int _exp;            // Điểm kinh nghiệm hiện tại

    // Danh sách 4 ô trang bị đang mặc trên người: 0 = Mũ, 1 = Áo, 2 = Giày, 3 = Kiếm
    public List<ItemModel> itemBody = new List<ItemModel>();

    // Danh sách 40 ô chứa vật phẩm trong túi đồ
    public List<ItemBag> itemToBag = new List<ItemBag>();

    // Hàm khởi tạo chỉ số mặc định cân bằng cho nhân vật cấp 1
    public PlayerModel()
    {
        this._speed = 1.2f;
        this._isLive = true;
        this._maxHP = 20;
        this._health = 20;
        this._level = 1;
        this._armor = 1;
        this._dame = 4;
        this._exp = 0;
        this.isPlayer = true;
    }

    // Hàm khởi tạo đầy đủ tham số
    public PlayerModel(float speed, bool islive, int maxHp, float health, int level, int armor, float dame, int exp, bool player)
    {
        this._speed = speed;
        this._isLive = islive;
        this._maxHP = maxHp;
        this._health = health;
        this._level = level;
        this._armor = armor;
        this._dame = dame;
        this._exp = exp;
        this.isPlayer = player;
    }

    // Khởi tạo sẵn 4 ô trang bị trống trên người
    public void initItemBody()
    {
        itemBody.Clear();
        for (int i = 0; i < 4; i++)
        {
            itemBody.Add(new ItemModel());
        }
    }

    // Khởi tạo sẵn 40 ô trống trong túi đồ
    public void initItemToBag()
    {
        itemToBag.Clear();
        for (int i = 0; i < 40; i++)
        {
            itemToBag.Add(new ItemBag(new ItemModel(), 0, true));
        }
    }

    // Cộng thêm điểm kinh nghiệm
    public void setExp(int exp)
    {
        this._exp += exp;
    }

    // Cập nhật vật phẩm tại vị trí index trong túi đồ (kiểm tra phạm vi để tránh lỗi tràn mảng)
    public void ChangItemInBag(int index, ItemBag itemBag)
    {
        if (index < 0 || index >= itemToBag.Count)
        {
            return;
        }
        itemToBag[index] = itemBag;
    }

    // Mặc trang bị lên người và cộng chỉ số tương ứng cho nhân vật
    public void getPowerItem(ItemModel item, CanvasController canvas)
    {
        if (item == null)
        {
            return;
        }

        switch (item.type)
        {
            case 1:
                // Mũ -> tăng máu tối đa và cập nhật thanh máu
                itemBody[0] = item;
                this._maxHP += item.HP;
                if (canvas != null)
                {
                    canvas.UpdateHP(this._health, _maxHP);
                    canvas.initInfoHp(this._health, this._maxHP);
                }
                break;
            case 2:
                // Áo -> tăng giáp
                itemBody[1] = item;
                this._armor += item.Armor;
                break;
            case 3:
                // Giày -> tăng tốc độ (chia 10f để ra số thập phân, tránh lỗi chia số nguyên ra 0)
                itemBody[2] = item;
                this._speed += item.Speed / 10f;
                break;
            case 4:
                // Kiếm -> tăng sát thương
                itemBody[3] = item;
                this._dame += item.dame;
                break;
            default:
                break;
        }
    }

    // Tháo trang bị, làm trống ô trên người và trừ lại chỉ số đã cộng
    public void subPowerItem(ItemModel item, CanvasController canvas)
    {
        if (item == null)
        {
            return;
        }

        switch (item.type)
        {
            case 1:
                // Tháo mũ: đặt lại ô mũ thành rỗng và trừ máu tối đa
                itemBody[0] = new ItemModel();
                this._maxHP -= item.HP;

                // Giữ máu tối đa >= 1 và máu hiện tại không vượt quá máu tối đa
                if (this._maxHP < 1)
                {
                    this._maxHP = 1;
                }
                if (this._health > this._maxHP)
                {
                    this._health = this._maxHP;
                }

                if (canvas != null)
                {
                    canvas.UpdateHP(this._health, _maxHP);
                    canvas.initInfoHp(this._health, this._maxHP);
                }
                break;
            case 2:
                // Tháo áo: đặt lại ô áo thành rỗng và trừ giáp (không cho âm)
                itemBody[1] = new ItemModel();
                this._armor -= item.Armor;
                if (this._armor < 0)
                {
                    this._armor = 0;
                }
                break;
            case 3:
                // Tháo giày: đặt lại ô giày thành rỗng và trừ tốc độ (giữ tối thiểu 0.8)
                itemBody[2] = new ItemModel();
                this._speed -= item.Speed / 10f;
                if (this._speed < 0.8f)
                {
                    this._speed = 0.8f;
                }
                break;
            case 4:
                // Tháo kiếm: đặt lại ô kiếm thành rỗng và trừ sát thương (giữ tối thiểu 1)
                itemBody[3] = new ItemModel();
                this._dame -= item.dame;
                if (this._dame < 1)
                {
                    this._dame = 1;
                }
                break;
            default:
                break;
        }
    }

    // Tăng 1 cấp cho nhân vật: cộng chỉ số đều đặn, không nhân theo đồ đang mặc để tránh sát thương quá lỗi
    public void UpLevel()
    {
        // Trừ lượng kinh nghiệm cần của cấp cũ, giữ lại phần EXP dư cho cấp tiếp theo
        int expNeeded = ExpToUpLevel();
        this._exp -= expNeeded;
        if (this._exp < 0)
        {
            this._exp = 0;
        }

        this._level += 1;

        // Mỗi cấp cộng cố định: +8 Máu tối đa, +2 Sát thương, +1 Giáp (dễ cân bằng qua từng màn)
        this._maxHP += 8;
        this._health += 8;
        if (this._health > this._maxHP)
        {
            this._health = this._maxHP;
        }

        this._dame += 2;
        this._armor += 1;

        // Tăng nhẹ tốc độ chạy nhưng giới hạn tối đa 2.2f để dễ điều khiển
        if (this._speed < 2.2f)
        {
            this._speed += 0.08f;
        }
    }

    // Đánh dấu nhân vật đã chết
    public void PlayerDie()
    {
        this._isLive = false;
    }

    // Tính số điểm kinh nghiệm cần thiết để lên cấp tiếp theo (cấp hiện tại x 15)
    public int ExpToUpLevel()
    {
        int exptempalte = 15;
        return this._level * exptempalte;
    }
}

// Lớp đại diện cho 1 ô vật phẩm trong túi đồ (dùng để lưu xuống file save)
[System.Serializable]
public class ItemBag
{
    public int quantity;        // Số lượng vật phẩm trong ô
    public bool isEmpty;        // Ô này có đang trống hay không
    public ItemModel itemModel; // Thông tin vật phẩm nằm trong ô

    public ItemBag(ItemModel itemModel, int quantity, bool isEmpty)
    {
        this.quantity = quantity;
        this.itemModel = itemModel;
        this.isEmpty = isEmpty;
    }
}
