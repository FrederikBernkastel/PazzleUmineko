using UnityEngine;

public interface ISpace<T> where T : class
{
    public void Return(T obj);
    public bool TryAddObjectInSpace(T obj, Vector3 hitPoint, Camera tempCamera);
    public void SavePoint(Transform draggableObject);
    public Plane GetPlane(Camera tempCamera);
    public void AddObjectInSpace(T obj, Vector3 hitPoint);
}