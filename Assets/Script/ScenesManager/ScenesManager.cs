using UnityEngine;
using UnityEngine.SceneManagement;

// Script đơn giản gắn vào các nút UI để chuyển tới màn chơi có chỉ số numberScenes trong Build Settings
public class ScenesManager : MonoBehaviour
{
    public int numberScenes; // Số thứ tự (Build Index) của màn chơi muốn chuyển tới

    // Được gọi từ sự kiện OnClick của Button
    public void NextScenes()
    {
        // Đưa tốc độ thời gian về bình thường trước khi chuyển màn (tránh bị đứng hình do timeScale == 0)
        Time.timeScale = 1f;
        SceneManager.LoadScene(numberScenes);
    }
}
