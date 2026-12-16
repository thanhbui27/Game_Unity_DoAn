// Interface chung cho các script cần lưu và tải dữ liệu game (PlayerController, InventoryManager...)
public interface IDataSaveGame
{
    // Tải dữ liệu từ GameData vào script
    void LoadData(GameData gameData);

    // Ghi dữ liệu hiện tại của script vào GameData để lưu xuống file
    void SaveData(ref GameData gameData);
}
