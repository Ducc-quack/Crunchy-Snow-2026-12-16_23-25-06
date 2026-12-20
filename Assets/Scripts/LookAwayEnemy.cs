using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class LookAwayEnemy : MonoBehaviour
{
    private enum EnemyState {Waiting, Chasing}
    public Transform player;
    public Camera playerCamera;
    private Renderer enemyRenderer;
    private NavMeshAgent agent;
    public float moveSpeed = 5f;
    public float WalkAwayDistance;
    public bool requireLineOfSight = true;
    public LayerMask obstacleMask;
    public AudioSource scareAudio;
    public Animator animator;
    public string chaseAnimBool = "IsChasing";
    public UnityEvent onScareTriggered;
    private EnemyState currentState = EnemyState.Waiting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRenderer = GetComponentInChildren<Renderer>();
        agent = GetComponent<NavMeshAgent>();

        playerCamera = Camera.main;
        player = playerCamera.transform;

        agent.speed  = moveSpeed;
        agent.isStopped = true;
    }

    // Update is called once per frame
    void Update()
    {
        bool isVisible = IsVisibleToCamera();
        
        if (currentState == EnemyState.Waiting)
        {
            if (isVisible)
            {
                TriggerScare();
            }
            else if (Vector3.Distance(transform.position, player.position) >= WalkAwayDistance)
            {
                Destroy(gameObject);
            }
        }
        else if (currentState == EnemyState.Chasing)
        {
            if (!isVisible)
            {
                Destroy(gameObject);
                return;
            }

            MoveTowardPlayer();
        }
    }

    private void TriggerScare()
    {
        currentState = EnemyState.Chasing;

        if (agent != null && agent.enabled) agent.isStopped = false;
        if (animator != null && !string.IsNullOrEmpty(chaseAnimBool)) animator.SetBool(chaseAnimBool, true);
        if (scareAudio != null) scareAudio.Play();
        onScareTriggered?.Invoke();
    }

    private void MoveTowardPlayer()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            transform.LookAt(targetPos);
        }
    }

        private bool IsVisibleToCamera()
    {
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(playerCamera);
        if (!GeometryUtility.TestPlanesAABB(frustumPlanes, enemyRenderer.bounds)) return false;

        if (requireLineOfSight)
        {
            Vector3 origin = playerCamera.transform.position;
            Vector3 target = enemyRenderer.bounds.center;
            Vector3 direction = target - origin;

            if (Physics.Raycast(origin, direction.normalized, direction.magnitude, obstacleMask)) return true;
        }
        return true;
    }
}
