using System;
using UnityEngine;

public static class SaveManager
{
#if UNITY_EDITOR
    public static string PathSaveGameFile { get; } = System.IO.Path.Combine(Application.dataPath, "Saves");
    public static string NameSaveGameFile { get; } = "savegame";
    public static string FormatSaveGameFile { get; } = "json";
#else
    public static string PathSaveGameFile { get; } = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName), "Saves");
    public static string NameSaveGameFile { get; } = "savegame";
    public static string FormatSaveGameFile { get; } = "json";
#endif

    [Serializable]
    public class GameData : IService
    {
        public int numberLevel;
        public PazzleInfoInPool[] listPazzlesInPool;
        public PazzleInfoInBoard[] listPazzlesInBoard;

        [Serializable]
        public struct PazzleInfoInPool
        {
            public string number;
            public ForwardSide side;
        }

        [Serializable]
        public struct PazzleInfoInBoard
        {
            public string number;
            public ForwardSide side;
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 scale;
            public bool isEnd;
        }

        public enum ForwardSide { Up, Left, Right, Down }
    }
}