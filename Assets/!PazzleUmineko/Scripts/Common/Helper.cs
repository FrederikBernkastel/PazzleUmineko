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
        Vector2 pivot = new(0.5f, 0.5f); // center of the texture
        float pixelsPerUnit = 100.0f; // pixels per unit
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