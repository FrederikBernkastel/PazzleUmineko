using System.Collections.Generic;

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