using DG.Tweening;
using UnityEngine;

public class Bootstrap_Background : MonoBehaviour
{
    [SerializeField] private ParticleSystem ps;

    [SerializeField] private Transform animSphere;

    [SerializeField] private float speedVelocity;

    private Vector3 vectorAnim;

    private void OnDestroy()
    {
        GameStorage.StaticParticleSystem = null;
    }

    private void Start()
    {
        GameStorage.StaticParticleSystem = ps;

        RandomizeVectorSphereAnim();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(5f).AppendCallback(() => RandomizeVectorSphereAnim());
        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.Play();
    }

    private void Update()
    {
        Vector3 temp = vectorAnim * speedVelocity * Time.deltaTime;
        animSphere.localRotation = Quaternion.Slerp(
            animSphere.localRotation, 
            Quaternion.Euler(temp.x, temp.y, temp.z) * animSphere.localRotation, 
            Time.deltaTime);
    }

    private void RandomizeVectorSphereAnim()
    {
        vectorAnim = Random.insideUnitSphere.normalized;
    }
}
