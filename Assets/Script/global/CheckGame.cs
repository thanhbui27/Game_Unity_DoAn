using System.Collections;
using UnityEngine;

// Script kiểm tra điều kiện thắng game ở màn Boss cuối: khi cả 2 Boss Rồng bị tiêu diệt thì hiện màn hình Win
public class CheckGame : MonoBehaviour
{
    public GameObject screenWin;  // Prefab màn hình chiến thắng
    public float timeDelay = 5f;  // Thời gian chờ sau khi hạ Boss rồi mới hiện bảng Win

    // Cờ đánh dấu đã kích hoạt chiến thắng để không gọi Coroutine lặp lại mỗi frame trong Update()
    private bool isWinTriggered = false;

    void Update()
    {
        if (isWinTriggered)
        {
            return;
        }

        // Khi không còn thấy cả 2 Boss Rồng trong Scene thì bắt đầu đếm ngược hiện màn hình chiến thắng
        if (GameObject.Find("Dragon Boss") == null && GameObject.Find("Dragon Boss 1.0") == null)
        {
            isWinTriggered = true;
            StartCoroutine(DelayDisplayScreen());
        }
    }

    // Chờ đủ thời gian rồi hiện màn hình chiến thắng và tạm dừng game
    IEnumerator DelayDisplayScreen()
    {
        yield return new WaitForSecondsRealtime(timeDelay);

        if (screenWin != null)
        {
            // Tạm dừng game khi hiện màn hình Win để tránh bị cầu lửa/quái còn sót đánh chết sau khi đã thắng
            Time.timeScale = 0f;
            Instantiate(screenWin);
        }

        Destroy(gameObject);
    }
}
