using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class GlobalStorage : MonoBehaviour, IService
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera backCamera;
    [SerializeField] private LevelSO[] listLevels;
    [SerializeField] private RenderTexture rt;
    [SerializeField] private AudioMixer audioMixer;

    public IReadOnlyList<LevelSO> Levels { get; private set; }
    public Camera MainCamera => mainCamera;
    public Camera BackCamera => backCamera;
    public RenderTexture RT => rt;
    public AudioMixer AudioMixer => audioMixer;
    public LevelSO CurrentLevel { get; set; }

    public void Initialize()
    {
        Levels = new List<LevelSO>(listLevels);
    }

    public void Dispose()
    {
        
    }
}
