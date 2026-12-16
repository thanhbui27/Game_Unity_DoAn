using System;
using System.IO;
using UnityEngine;

// Lớp tiện ích chuyên đọc, ghi và xóa file lưu game (định dạng JSON) trên máy người chơi
public class SaveFile
{
    private string dataDirPath = "";  // Thư mục lưu file (thường là Application.persistentDataPath)
    private string dataFileName = ""; // Tên file lưu game

    public SaveFile(string dirPath, string fileName)
    {
        this.dataDirPath = dirPath;
        this.dataFileName = fileName;
    }

    // Đọc nội dung file JSON và chuyển ngược lại thành đối tượng GameData
    public GameData LoadGame()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        GameData data = null;

        try
        {
            if (File.Exists(fullPath))
            {
                string dataToLoad = "";
                // Dùng khối 'using' để tự động đóng file an toàn sau khi đọc xong (hoặc khi có lỗi)
                using (FileStream file = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                using (StreamReader streamReader = new StreamReader(file))
                {
                    dataToLoad = streamReader.ReadToEnd();
                }

                data = JsonUtility.FromJson<GameData>(dataToLoad);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }

        return data;
    }

    // Chuyển đối tượng GameData thành chuỗi JSON và ghi xuống ổ đĩa
    public void SaveGame(GameData data)
    {
        if (data == null)
        {
            return;
        }

        try
        {
            string fullPath = Path.Combine(dataDirPath, dataFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            string dataStore = JsonUtility.ToJson(data, true);

            // Dùng khối 'using' để đảm bảo file được ghi đầy đủ và đóng lại ngay
            using (FileStream file = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            using (StreamWriter streamWriter = new StreamWriter(file))
            {
                streamWriter.Write(dataStore);
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    // Xóa file save cũ (được gọi khi người chơi bấm New Game)
    public void RemoveFile()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    // Kiểm tra xem file save có tồn tại trên máy không
    public bool IsExistFile()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        return File.Exists(fullPath);
    }
}
