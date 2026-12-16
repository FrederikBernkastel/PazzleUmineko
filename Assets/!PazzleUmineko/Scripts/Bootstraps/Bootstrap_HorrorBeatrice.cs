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
    [SerializeField] private float smoothSpeed = 10f;

    [Header("Настройки")]
    public Transform player;
    public float followDistance = 3f;      // дистанция следования
    public float stopDistance = 1.5f;     // когда считать, что «догнал»

    private Vector3 smoothedTarget;
    private Vector3 targetPosition;

    private void Start()
    {
        //navMeshAgent.autoBraking = false;

        SetNewDestination();
    }

    private void OnDestroy()
    {
        
    }

    private void Update()
    {
        targetPosition = player.position - player.forward * followDistance;
        smoothedTarget = Vector3.Lerp(smoothedTarget, targetPosition, smoothSpeed * Time.deltaTime);
        navMeshAgent.SetDestination(player.position);
        Debug.Log(smoothedTarget + "|||" + player.position);
        Vector3 moveDirection = navMeshAgent.velocity.normalized;
        if (moveDirection.sqrMagnitude > 0.1f)
        {
            Quaternion turn180 = Quaternion.Euler(0, 180, 0);
            Quaternion targetRot = Quaternion.LookRotation(moveDirection) * turn180;
            navMeshAgent.transform.rotation = Quaternion.Slerp(navMeshAgent.transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            Debug.Log("YESSSSSSSSSSSSSSSSSS");
        }

        //if (HasReachedDestination())
        //{
        //    SetNewDestination();
        //}
    }

    private void SetNewDestination()
    {
        var randomPoint = GetRandomNavMeshPoint(navMeshAgent.transform.position, patrolRadius);
        navMeshAgent.SetDestination(randomPoint);
    }

    private bool HasReachedDestination()
    {
        // Не проверяем, пока строится путь
        if (navMeshAgent.pathPending)
            return false;

        // Основная проверка: расстояние до цели меньше порога остановки
        if (navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            // Дополнительная страховка: нет пути ИЛИ агент стоит
            if (!navMeshAgent.hasPath || navMeshAgent.velocity.sqrMagnitude < 0.01f)
                return true;
        }

        return false;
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
