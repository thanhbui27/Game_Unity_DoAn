using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Script Singleton quản lý việc tạo game mới, lưu dữ liệu tự động và tải lại màn chơi đã lưu
public class DataSaveGameManager : MonoBehaviour
{
    [Header("File Store config")]
    private GameData gameData;                         // Dữ liệu game đang giữ trong bộ nhớ

    [SerializeField] private string fileName;          // Tên file save (cấu hình trong Inspector)
    private SaveFile savefile;                         // Lớp hỗ trợ đọc/ghi file JSON xuống ổ đĩa
    public static DataSaveGameManager instance { get; private set; }

    [Header("Auto Saving Configuration")]
    [SerializeField] private float autoSaveTimeSeconds = 10f; // Chu kỳ tự động lưu game (giây)

    public List<IDataSaveGame> dataSaveGames;          // Danh sách các script cần lưu/tải trong màn hiện tại
    private Coroutine autoSaveCoroutine;

    // Cờ đánh dấu vừa bấm New Game để đảm bảo không tải nhầm dữ liệu cũ hay bị AutoSave ghi đè
    private bool isStartingNewGame = false;

    public void Awake()
    {
        // Đảm bảo chỉ có duy nhất 1 DataSaveGameManager tồn tại xuyên suốt các màn chơi
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        DontDestroyOnLoad(gameObject);

        savefile = new SaveFile(Application.persistentDataPath, fileName);
    }

    private void OnEnable()
    {
        // Đăng ký sự kiện để mỗi khi load màn chơi mới sẽ tự tải dữ liệu vào màn đó
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Tự động chạy mỗi khi một Scene mới được tải xong
    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        this.dataSaveGames = LoadAllIDataSaveGame();

        // Nếu vừa bấm New Game thì truyền thẳng dữ liệu mới sạch sẽ vào màn chơi (không đọc lại file cũ)
        if (isStartingNewGame)
        {
            isStartingNewGame = false;
            ApplyGameDataToScene();
        }
        else
        {
            LoadGame();
        }

        // Dừng vòng lặp tự động lưu cũ (nếu có) trước khi tạo vòng lặp mới
        if (autoSaveCoroutine != null)
        {
            StopCoroutine(autoSaveCoroutine);
            autoSaveCoroutine = null;
        }

        // Chỉ bật tự động lưu khi đang ở trong màn chơi (không lưu ở màn hình Start index 0)
        if (scene.buildIndex != 0)
        {
            autoSaveCoroutine = StartCoroutine(AutoSave());
        }
    }

    // Bắt đầu chơi mới: dừng AutoSave, xóa sạch file save cũ, tạo lại nhân vật & túi đồ trống rồi vào màn 1
    public void NewGame()
    {
        // 1. Dừng ngay AutoSave và xóa danh sách object của màn cũ để tránh ghi đè dữ liệu cũ lên file mới
        if (autoSaveCoroutine != null)
        {
            StopCoroutine(autoSaveCoroutine);
            autoSaveCoroutine = null;
        }
        if (dataSaveGames != null)
        {
            dataSaveGames.Clear();
        }

        // 2. Đảm bảo savefile đã được khởi tạo
        if (savefile == null)
        {
            savefile = new SaveFile(Application.persistentDataPath, fileName);
        }

        // 3. Tạo dữ liệu GameData hoàn toàn mới (Player Lv1, trang bị trống, 40 ô túi đồ trống)
        Time.timeScale = 1f;
        isStartingNewGame = true;
        this.gameData = new GameData();
        this.gameData.SceneIndex = 1;
        this.gameData.player = new PlayerModel();
        this.gameData.player.initItemBody();
        this.gameData.player.initItemToBag();

        // 4. Xóa file save cũ trên máy và lưu file mới tinh xuống đĩa
        savefile.RemoveFile();
        savefile.SaveGame(this.gameData);

        // 5. Chuyển sang màn đầu tiên (Map 2, buildIndex = 1)
        SceneManager.LoadScene(1);
    }

    // Đọc file save trên đĩa và đổ dữ liệu vào các script trong màn chơi
    public void LoadGame()
    {
        if (savefile == null)
        {
            savefile = new SaveFile(Application.persistentDataPath, fileName);
        }

        this.gameData = savefile.LoadGame();

        // Nếu chưa có file save thì dừng lại để tránh truyền null gây lỗi
        if (this.gameData == null)
        {
            Debug.LogWarning("game data not found");
            return;
        }

        ApplyGameDataToScene();
    }

    // Truyền dữ liệu gameData hiện tại vào tất cả các script implement IDataSaveGame (Player, Inventory...)
    private void ApplyGameDataToScene()
    {
        if (this.gameData == null || dataSaveGames == null)
        {
            return;
        }

        foreach (IDataSaveGame dataSaveGame in dataSaveGames)
        {
            dataSaveGame.LoadData(this.gameData);
        }
    }

    // Hàm gọi khi người chơi bấm nút "Continue" ở màn hình Start để vào lại màn chơi đã lưu
    public void LoadDataGame()
    {
        if (savefile == null)
        {
            savefile = new SaveFile(Application.persistentDataPath, fileName);
        }

        this.gameData = savefile.LoadGame();

        // Nếu không tìm thấy dữ liệu thì chuyển sang tạo game mới
        if (this.gameData == null)
        {
            NewGame();
            return;
        }

        Time.timeScale = 1f;
        isStartingNewGame = false;

        // Kiểm tra SceneIndex hợp lệ (tránh trường hợp load ngược về màn hình Start index 0)
        int targetScene = this.gameData.SceneIndex;
        if (targetScene <= 0 || targetScene >= SceneManager.sceneCountInBuildSettings)
        {
            targetScene = 1;
        }

        SceneManager.LoadScene(targetScene);
    }

    // Thu thập dữ liệu từ các script trong màn chơi và ghi xuống file JSON
    public void SaveGame()
    {
        // Không lưu trong lúc đang chuyển sang New Game
        if (isStartingNewGame)
        {
            return;
        }

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        // Không lưu khi đang ở màn hình Start (0), màn Boss cuối (6) hoặc khi chưa có dữ liệu
        if (currentSceneIndex == 0 || currentSceneIndex == 6 || this.gameData == null)
        {
            return;
        }

        if (dataSaveGames != null)
        {
            foreach (IDataSaveGame dataSaveGame in dataSaveGames)
            {
                // Kiểm tra object chứa script còn tồn tại không (tránh lỗi nếu Player vừa chết và bị hủy)
                MonoBehaviour mb = dataSaveGame as MonoBehaviour;
                if (mb != null)
                {
                    dataSaveGame.SaveData(ref gameData);
                }
            }
        }

        this.gameData.SceneIndex = currentSceneIndex;
        this.gameData.lastUpdated = System.DateTime.Now.ToBinary();
        savefile.SaveGame(gameData);
    }

    // Kiểm tra xem trên máy người chơi đã có file save hay chưa (để hiện nút Continue ở Start Screen)
    public bool CheckFileLocal()
    {
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);
        return File.Exists(fullPath);
    }

    // Tự động lưu game khi người chơi tắt ứng dụng
    private void OnApplicationQuit()
    {
        SaveGame();
    }

    // Coroutine lặp vô hạn để tự động lưu game sau mỗi autoSaveTimeSeconds giây
    private IEnumerator AutoSave()
    {
        while (true)
        {
            yield return new WaitForSeconds(autoSaveTimeSeconds);
            SaveGame();
            Debug.Log("Auto Saved Game");
        }
    }

    // Tìm tất cả các script trong màn chơi hiện tại có cài đặt interface IDataSaveGame
    public List<IDataSaveGame> LoadAllIDataSaveGame()
    {
        // Dùng FindObjectsByType theo chuẩn mới của Unity 6
        IEnumerable<IDataSaveGame> dataSaveGameObject = FindObjectsByType<MonoBehaviour>().OfType<IDataSaveGame>();
        return new List<IDataSaveGame>(dataSaveGameObject);
    }
}
