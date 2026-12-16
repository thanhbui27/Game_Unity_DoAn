using UnityEngine;
using UnityEngine.UI;

// Script quản lý các nút bấm ở màn hình bắt đầu game (Start Scenes): New Game, Continue, Setting
public class UIManagerStart : MonoBehaviour
{
    public GameObject UiStart;     // Panel chứa các nút chính của màn hình Start
    public GameObject UISetting;   // Panel cài đặt âm thanh
    public GameObject btncontinue; // Prefab nút "Continue" (chỉ sinh ra khi đã có file save trên máy)

    private void Start()
    {
        // Đảm bảo thời gian chạy bình thường khi quay về màn hình Start
        Time.timeScale = 1f;

        // Nếu trên máy đã có file save thì sinh thêm nút Continue lên đầu danh sách nút
        GameObject btnUi = GameObject.Find("Btn UI");
        if (btnUi != null && btncontinue != null && DataSaveGameManager.instance != null && DataSaveGameManager.instance.CheckFileLocal())
        {
            GameObject btnctn = Instantiate(btncontinue, Vector3.zero, Quaternion.identity);
            btnctn.transform.SetParent(btnUi.transform, false);
            btnctn.transform.SetSiblingIndex(0);

            // Gán trực tiếp sự kiện bấm nút Continue vào chính UIManagerStart trong Scene để chạy chắc chắn
            Button btn = btnctn.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(LoadGame);
            }
        }
    }

    // Chuyển qua lại giữa bảng Start chính và bảng cài đặt âm thanh
    public void ToggleUiSetting()
    {
        if (UISetting == null || UiStart == null)
        {
            return;
        }

        if (!UISetting.activeSelf)
        {
            UiStart.SetActive(false);
            UISetting.SetActive(true);
        }
        else
        {
            UiStart.SetActive(true);
            UISetting.SetActive(false);
        }
    }

    // Bắt đầu chơi lại từ đầu (gắn vào nút New Game)
    public void NewGame()
    {
        if (DataSaveGameManager.instance != null)
        {
            DataSaveGameManager.instance.NewGame();
        }
    }

    // Chơi tiếp từ file đã lưu (gắn vào nút Continue)
    public void LoadGame()
    {
        if (DataSaveGameManager.instance != null)
        {
            DataSaveGameManager.instance.LoadDataGame();
        }
    }
}
