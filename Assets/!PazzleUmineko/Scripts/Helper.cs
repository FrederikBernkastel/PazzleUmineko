using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class Helper
{
#if UNITY_EDITOR
    public static void ExitApplication() => EditorApplication.ExitPlaymode();
#else
    public static void ExitApplication() => Application.Quit();
#endif

    public static Sprite TextureToSprite(Texture2D texture)
    {
        Rect rect = new(0f, 0f, texture.width, texture.height);
        Vector2 pivot = new(0.5f, 0.5f); // По умолчанию используется центр текстуры
        float pixelsPerUnit = 100.0f; // Опционально: количество пикселей на единицу измерения
        return Sprite.Create(texture, rect, pivot, pixelsPerUnit);
    }

    public static void DebugList<T>(IEnumerable<T> list)
    {
        foreach (var s in list)
        {
            Debug.Log(s);
        }
    }
}

public static class ArrayExtensions
{
    public static bool IsValidIndex<T>(this T[] array, int index)
    {
        return array != null && index >= 0 && index < array.Length;
    }

    public static bool IsValidIndex<T>(this IReadOnlyCollection<T> array, int index)
    {
        return array != null && index >= 0 && index < array.Count;
    }
}

public static class ServiceLocatorExtensions
{
    public static TP Register<TP>(this TP newService) where TP : IService
    {
        return ServiceLocator.Register(newService);
    }

    public static TP Unregister<TP>(this TP _) where TP : IService
    {
        return ServiceLocator.Unregister<TP>();
    }

    public static TP Register<TP>(this TP newService, string name) where TP : IService
    {
        return ServiceLocator.Register(newService, name);
    }

    public static TP Unregister<TP>(this TP _, string name) where TP : IService
    {
        return ServiceLocator.Unregister<TP>(name);
    }
} 