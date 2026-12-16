using UnityEngine;

[CreateAssetMenu(fileName = "LevelSO", menuName = "GameScriptableObject/LevelSO", order = 1)]
public class LevelSO : ScriptableObject
{
    [SerializeField] public Texture2D endImage;
    [SerializeField] public GameObject psdImage;
}
