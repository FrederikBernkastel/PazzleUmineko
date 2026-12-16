using Cysharp.Threading.Tasks;
using System.IO;
using UnityEngine;

public static class FileManager
{
    public static bool IsExistFile(string pathName, string fileName, string formatName)
    {
        return File.Exists(Path.Combine(pathName, fileName + "." + formatName));
    }

    public static async UniTask SaveDataAsync<T>(string pathName, string fileName, string formatName, T gameData) where T : class
    {
        if (!Directory.Exists(pathName))
            Directory.CreateDirectory(pathName);

        var json = JsonUtility.ToJson(gameData, true);

        await File.WriteAllTextAsync(Path.Combine(pathName, fileName + "." + formatName), json);
    }

    public static async UniTask<T> LoadDataAsync<T>(string pathName, string fileName, string formatName) where T : class
    {
        if (IsExistFile(pathName, fileName, formatName))
        {
            string json = await File.ReadAllTextAsync(Path.Combine(pathName, fileName + "." + formatName));

            var data = JsonUtility.FromJson<T>(json);

            return data;
        }

        return null;
    }
}