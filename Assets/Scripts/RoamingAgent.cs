using UnityEngine;
using UnityEngine.AI;

public class RoamingAgent : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _wanderRadius;
    [SerializeField] private float _wanderReachDelta;

    private NavMeshAgent _agent;

    private Vector3 _roamTarget;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.updateRotation = false;
        _agent.updateUpAxis = false;
        _roamTarget = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(_roamTarget, transform.position) < _wanderReachDelta)
        {
            _roamTarget = RandomNavSphere(transform.position, _wanderRadius, -1);
            _agent.SetDestination(_roamTarget);
        }
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;

        randDirection += origin;

        NavMeshHit navHit;

        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);

        return navHit.position;
    }
}
