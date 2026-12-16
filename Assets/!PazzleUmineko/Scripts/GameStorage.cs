using System.Collections.Generic;
using UnityEngine;

public class GameStorage : MonoBehaviour, IService
{
    public static ParticleSystem StaticParticleSystem { get; set; }

    [SerializeField] private Transform colliderForPS;

    private List<SpriteRenderer> listEndObjectsPoints = new();

    public Dictionary<Transform, PazzleInfo> DicPairPazzle { get; } = new();

    public IReadOnlyList<SpriteRenderer> ListEndObjectsPoints { get; private set; }

    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        StaticParticleSystem = null;
    }
    
    public void Initialize()
    {
        ListEndObjectsPoints = listEndObjectsPoints;

        if (StaticParticleSystem != null)
        {
            StaticParticleSystem.collision.AddPlane(colliderForPS);
        }
    }

    public void Dispose()
    {

    }

    public void LoadPosition(Transform targetStorage)
    {
        listEndObjectsPoints.Clear();

        foreach (Transform s in targetStorage)
        {
            listEndObjectsPoints.Add(s.GetComponentInChildren<SpriteRenderer>());
        }

        ListEndObjectsPoints = listEndObjectsPoints;
    }
}

public class PazzleInfo
{
    public SpriteRenderer EndPosition { get; set; }
    public bool IsEnd { get; set; }
}
