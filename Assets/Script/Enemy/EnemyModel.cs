// Lớp lưu trữ toàn bộ chỉ số và thông tin của quái vật khi chạy game
public class EnemyModel
{
    public float _speed = 1f;       // Tốc độ di chuyển
    public bool _isLive = true;     // Trạng thái còn sống hay đã chết
    public int _maxHP;              // Máu tối đa
    public float _health;           // Máu hiện tại
    public int _level = 1;          // Cấp độ của quái (dùng để nhân sức mạnh)
    public int _armor = 1;          // Giáp (giảm sát thương nhận vào)
    public float _dame;             // Sát thương gây ra cho Player
    public int _exp;                // Kinh nghiệm cộng cho Player khi tiêu diệt quái

    // Khoảng cách phát hiện để đuổi theo và khoảng cách để bắt đầu đánh
    public float chaseDistanceThreshold, attackDistanceThreshold;

    // Hàm khởi tạo gán các chỉ số ban đầu cho quái
    public EnemyModel(float speed, bool islive, int maxHp, float health, int level, int armor, float dame, int exp, float chaseDistanceThreshold, float attackDistanceThreshold)
    {
        this._speed = speed;
        this._isLive = islive;
        this._maxHP = maxHp;
        this._health = health;
        this._level = level;
        this._armor = armor;
        this._dame = dame;
        this._exp = exp;

        this.chaseDistanceThreshold = chaseDistanceThreshold;
        this.attackDistanceThreshold = attackDistanceThreshold;
    }

    // Đánh dấu quái đã chết
    public void EnemyDie()
    {
        this._isLive = false;
    }
}
