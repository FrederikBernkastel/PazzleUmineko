using DG.Tweening;
using UnityEngine;

public class AnimationBackground : MonoBehaviour, IService
{
    [SerializeField] private Transform target1;
    [SerializeField] private Transform target2;

    [SerializeField] private float duration;

    [SerializeField] private SpriteRenderer[] ListSprite;

    private Vector3 position1;
    private Vector3 position2;
    private Vector3 position3;

    private Tween animation;

    private int index;

    public void Initialize()
    {
        position1 = target1.position;
        position2 = target2.position;

        position3 = position1 - position2 + position1;

        animation = DOTween.Sequence()
            .AppendCallback(AnimationFunction)
            .Append(target1.DOMove(position3, duration).From(position1).SetEase(Ease.Linear))
            .Join(target2.DOMove(position1, duration).From(position2).SetEase(Ease.Linear))
            .AppendCallback(AnimationFunction)
            .Append(target1.DOMove(position1, duration).From(position2).SetEase(Ease.Linear))
            .Join(target2.DOMove(position3, duration).From(position1).SetEase(Ease.Linear))
            .SetLoops(-1, LoopType.Restart)
            .SetAutoKill(false);

        animation.Play();
    }

    private void AnimationFunction()
    {
        foreach (var s in ListSprite)
        {
            s.sprite = Helper.TextureToSprite(ServiceLocator.Get<GlobalStorage>().Levels[index].endImage);

            index++;

            if (index >= ServiceLocator.Get<GlobalStorage>().Levels.Count)
            {
                index = 0;
            }
        }
    }

    public void Dispose()
    {
        animation.Kill();
    }
}
