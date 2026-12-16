using Cysharp.Threading.Tasks;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using UnityEngine.SceneManagement;

public static class SwitchesScenes
{
    public static async UniTask BootToMenu()
    {
        await SceneLoaderService.LoadAsync(Consts.SCENE_LOADING_SCREEN, null, LoadSceneMode.Additive);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Show");

        await SceneLoaderService.LoadAsync(Consts.SCENE_BACKGROUND, ServiceLocator.Get<LoadingScreen>(), LoadSceneMode.Additive);

        await SceneLoaderService.LoadAsync(Consts.SCENE_GENERAL_MENU, ServiceLocator.Get<LoadingScreen>(), LoadSceneMode.Additive);

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM);

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).SetTrigger("Show");
        ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage");

        SceneManager.SetActiveScene(SceneManager.GetSceneByName(Consts.SCENE_BACKGROUND));

        await UniTask.Delay(2000);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Hide");
    }

    public static async UniTask MenuToContinueGame()
    {
        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Show");

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).SetTrigger("Hide");

        var gameData = await FileManager.LoadDataAsync<SaveManager.GameData>(
            SaveManager.PathSaveGameFile, 
            SaveManager.NameSaveGameFile, 
            SaveManager.FormatSaveGameFile);

        ServiceLocator.Get<GlobalStorage>().CurrentLevel = ServiceLocator.Get<GlobalStorage>().Levels[gameData.numberLevel];

        await SceneLoaderService.LoadAsync(Consts.SCENE_PAZZLE_GAMEPLAY, ServiceLocator.Get<LoadingScreen>(), LoadSceneMode.Additive);

        Game.ApplyGameData(gameData);

        await UniTask.Delay(2000);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Hide");

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("Play");
    }

    public static async UniTask MenuToGame(LevelSO levelInfo)
    {
        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Show");

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).SetTrigger("Hide");

        ServiceLocator.Get<GlobalStorage>().CurrentLevel = levelInfo;

        await SceneLoaderService.LoadAsync(Consts.SCENE_PAZZLE_GAMEPLAY, ServiceLocator.Get<LoadingScreen>(), LoadSceneMode.Additive);

        SaveManager.GameData gameData = new();

        Game.CreateDafaultGameData(gameData);

        Game.ApplyGameData(gameData);

        await UniTask.Delay(2000);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Hide");

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("Play");
    }

    public static async UniTask FinishGameToMenu()
    {
        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Show");

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("NoPlay");

        if (SceneManager.GetSceneByName(Consts.SCENE_PAZZLE_GAMEPLAY).isLoaded)
        {
            await SceneLoaderService.UnloadAsync(Consts.SCENE_PAZZLE_GAMEPLAY, ServiceLocator.Get<LoadingScreen>());
        }
        else
        {
            throw new System.Exception();
        }

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).SetTrigger("Show");
        ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage");

        await UniTask.Delay(2000);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Hide");
    }

    public static async UniTask QuickMenuGameToMenu()
    {
        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Show");

        ServiceLocator.Get<FSM>(Consts.GAME_FSM).SetTrigger("NoPlay");

        SaveManager.GameData gameData = new();

        Game.SaveGameData(gameData);

        gameData.numberLevel = ServiceLocator.Get<GlobalStorage>().Levels
            .IndexOfItem(ServiceLocator.Get<GlobalStorage>().CurrentLevel);

        await FileManager.SaveDataAsync(
            SaveManager.PathSaveGameFile, 
            SaveManager.NameSaveGameFile, 
            SaveManager.FormatSaveGameFile, 
            gameData);

        if (SceneManager.GetSceneByName(Consts.SCENE_PAZZLE_GAMEPLAY).isLoaded)
        {
            await SceneLoaderService.UnloadAsync(Consts.SCENE_PAZZLE_GAMEPLAY, ServiceLocator.Get<LoadingScreen>());
        }
        else
        {
            throw new System.Exception();
        }

        ServiceLocator.Get<FSM>(Consts.BORDER_MENU_FSM).SetTrigger("Show");
        ServiceLocator.Get<FSM>(Consts.MENU_FSM).SetTrigger("MenuPage");

        await UniTask.Delay(2000);

        ServiceLocator.Get<FSM>(Consts.LOADING_SCREEN_FSM).SetTrigger("Hide");
    }
}