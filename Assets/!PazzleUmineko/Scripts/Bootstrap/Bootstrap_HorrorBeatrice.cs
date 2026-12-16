using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class Bootstrap_HorrorBeatrice : MonoBehaviour
{
    [SerializeField] private NavMeshData navMeshData;
    [SerializeField] private NavMeshSurface navMeshSurface;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private float patrolRadius = 100f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Настройки")]
    public Transform player;
    public float followDistance = 3f;      // дистанция следования
    public float stopDistance = 1.5f;     // когда считать, что «догнал»

    private void Start()
    {
        SetNewDestination();
    }

    private void Update()
    {
        navMeshAgent.SetDestination(player.position);

        Vector3 moveDirection = navMeshAgent.velocity.normalized;

        if (moveDirection.sqrMagnitude > 0.1f)
        {
            Quaternion turn180 = Quaternion.Euler(0, 180, 0);
            Quaternion targetRot = Quaternion.LookRotation(moveDirection) * turn180;
            navMeshAgent.transform.rotation = Quaternion.Slerp(navMeshAgent.transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void SetNewDestination()
    {
        var randomPoint = GetRandomNavMeshPoint(navMeshAgent.transform.position, patrolRadius);
        navMeshAgent.SetDestination(randomPoint);
    }

    public static Vector3 GetRandomNavMeshPoint(Vector3 center, float radius, int areaMask = NavMesh.AllAreas)
    {
        const int maxAttempts = 30;
        var randomOffset = new Vector3();
        NavMeshHit hit;

        for (int i = 0; i < maxAttempts; i++)
        {
            // Случайная точка в сфере радиуса radius
            randomOffset = Random.insideUnitSphere * radius;
            randomOffset.y = 0f; // чтобы не улетать вверх/вниз слишком сильно

            if (NavMesh.SamplePosition(center + randomOffset, out hit, radius, areaMask))
            {
                return hit.position;
            }
        }

        // Если ничего не нашли — возвращаем центр (или можно вернуть default)
        return center;
    }
}
