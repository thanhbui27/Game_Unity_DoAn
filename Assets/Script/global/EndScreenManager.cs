using UnityEngine;
using UnityEngine.SceneManagement;

// Script quản lý màn hình Pause (khi bấm ESC) và màn hình Game Over (khi nhân vật chết)
public class EndScreenManager : MonoBehaviour
{
    public GameObject UiEnd;      // Panel chứa các nút chính (Chơi mới, Cài đặt, Thoát)
    public GameObject UISetting;  // Panel cài đặt âm thanh

    public static EndScreenManager Instance;

    public void Awake()
    {
        // Giữ duy nhất 1 màn hình Pause/EndScreen trên màn hình tại cùng 1 thời điểm
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            // Hủy bản sao thừa mới tạo (hủy luôn object cha nếu là prefab EndScreen)
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    // Khi màn hình này bị xóa, đặt Instance về null để lần sau có thể mở lại bình thường
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Tạm dừng game (skipGame = true) hoặc tiếp tục chơi (skipGame = false)
    public void ActionGame(bool skipGame)
    {
        if (skipGame)
        {
            Time.timeScale = 0;
        }
        else
        {
            CloseUi();
        }
    }

    // Bắt đầu chơi mới từ màn 1 (gắn vào nút New Game)
    public void NewGame()
    {
        Time.timeScale = 1f;
        if (DataSaveGameManager.instance != null)
        {
            DataSaveGameManager.instance.NewGame();
        }
    }

    // Chuyển đổi qua lại giữa bảng Pause/End và bảng cài đặt âm thanh
    public void ToggleUiAudioSetting()
    {
        if (UISetting == null || UiEnd == null)
        {
            return;
        }

        if (!UISetting.activeSelf)
        {
            UiEnd.SetActive(false);
            UISetting.SetActive(true);
        }
        else
        {
            UiEnd.SetActive(true);
            UISetting.SetActive(false);
        }
    }

    // Đóng màn hình Pause để chơi tiếp (nếu nhân vật đã chết rồi thì quay về màn hình Start để không bị kẹt)
    public void CloseUi()
    {
        Time.timeScale = 1f;

        // Nếu Player đã chết (không còn trong Scene) thì đưa về màn hình Start thay vì để màn chơi trống không
        if (GameObject.Find("Player") == null)
        {
            SceneManager.LoadScene(0);
            return;
        }

        if (transform.parent != null)
        {
            Destroy(transform.parent.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Thoát khỏi trò chơi (gắn vào nút Exit)
    public void ExitGame()
    {
        Time.timeScale = 1.0f;
        Application.Quit();
    }
}
