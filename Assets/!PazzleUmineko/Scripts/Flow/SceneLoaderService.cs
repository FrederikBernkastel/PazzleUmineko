using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

public static class SceneLoaderService
{
    private static Dictionary<string, SceneLoadData> _loadOperations = new();

    [RuntimeInitializeOnLoadMethod]
    static void Initialize()
    {
        _loadOperations = new();
    }

    public static async UniTask LoadAsync(string sceneName, IProgress<float> progress, LoadSceneMode loadSceneMode)
    {
        await LoadSceneIntervalAsync(sceneName, progress, loadSceneMode);

        if (loadSceneMode == LoadSceneMode.Single)
        {
            await UnloadLoadedScenesWithout(sceneName);
        }
    }

    public static async UniTask LoadAsync(string sceneName, IProgress<float> progress)
    {
        await LoadAsync(sceneName, progress, LoadSceneMode.Single);
    }

    public static async UniTask UnloadAsync(string sceneName, IProgress<float> progress)
    {
        if (_loadOperations.TryGetValue(sceneName, out SceneLoadData operation) == false)
            return;

        operation.RequestCount--;

        if (operation.RequestCount == 0)
        {
            await Addressables.UnloadSceneAsync(operation.Handle).ToUniTask(progress);
            _loadOperations.Remove(sceneName);
        }
    }

    private static UniTask LoadSceneIntervalAsync(string sceneName, IProgress<float> progress, LoadSceneMode loadSceneMode = LoadSceneMode.Single)
    {
        if (_loadOperations.TryGetValue(sceneName, out SceneLoadData operation))
        {
            operation.RequestCount++;
            return UniTask.CompletedTask;
        }

        AsyncOperationHandle<SceneInstance> handle = Addressables.LoadSceneAsync(sceneName, loadSceneMode);

        _loadOperations.Add(sceneName, new SceneLoadData(handle, 1));

        if (progress == null)
        {
            return handle.ToUniTask();
        }

        return handle.ToUniTask(progress);
    }

    private static async UniTask UnloadLoadedScenesWithout(string sceneName)
    {
        List<UniTask> unloadOperations = new(_loadOperations.Count);

        foreach (var s in _loadOperations.ToList())
        {
            if (s.Key != sceneName)
            {
                unloadOperations.Add(Addressables.UnloadSceneAsync(s.Value.Handle).ToUniTask());
                _loadOperations.Remove(s.Key);
            }
        }

        await UniTask.WhenAll(unloadOperations);
    }

    private class SceneLoadData
    {
        public AsyncOperationHandle<SceneInstance> Handle;
        public int RequestCount;

        public SceneLoadData(AsyncOperationHandle<SceneInstance> handle, int requestCount)
        {
            Handle = handle;
            RequestCount = requestCount;
        }
    }
}
