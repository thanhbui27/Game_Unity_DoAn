using System;

// Lớp chứa toàn bộ dữ liệu game sẽ được chuyển thành JSON để lưu/tải
[System.Serializable]
public class GameData
{
    public long lastUpdated;    // Thời điểm lưu game gần nhất (dạng số nhị phân của DateTime)
    public PlayerModel player;  // Toàn bộ chỉ số, trang bị và túi đồ của người chơi
    public int SceneIndex;      // Số thứ tự màn chơi (Build Index) đang chơi dở

    // Khởi tạo dữ liệu mặc định khi tạo game mới
    public GameData()
    {
        lastUpdated = DateTime.Now.ToBinary();
        SceneIndex = 1;
        player = new PlayerModel();
    }
}
