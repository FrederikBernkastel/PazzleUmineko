public interface ISaveObject
{
    public void SaveGameData(SaveManager.GameData gameData);
    public void ApplyGameData(SaveManager.GameData gameData);
    public void CreateDefaultGameData(SaveManager.GameData gameData);
}
