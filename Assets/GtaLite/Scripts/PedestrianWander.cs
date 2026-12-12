using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PedestrianWander : MonoBehaviour
{
    [SerializeField] private float walkRadius = 30f;
    [SerializeField] private float idleMin = 1f;
    [SerializeField] private float idleMax = 4f;
    [SerializeField] private float respawnDelay = 8f;
    [SerializeField] private float knockImpactSpeed = 3f;

    private NavMeshAgent _agent;
    private Vector3 _startPos;
    private bool _knocked;
    private float _nextPickTime;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _startPos = transform.position;
    }

    private void Update()
    {
        if (_knocked || Time.time < _nextPickTime) return;

        if (!_agent.hasPath || _agent.remainingDistance <= _agent.stoppingDistance)
        {
            _nextPickTime = Time.time + Random.Range(idleMin, idleMax);
            PickDestination();
        }
    }

    private void PickDestination()
    {
        Vector3 random = _startPos + Random.insideUnitSphere * walkRadius;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, walkRadius, NavMesh.AllAreas))
            _agent.SetDestination(hit.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_knocked) return;
        if (collision.collider.GetComponentInParent<CarController>() == null) return;
        if (collision.relativeVelocity.magnitude < knockImpactSpeed) return;

        StartCoroutine(KnockedDown());
        WantedLevel.Add(1);
    }

    private IEnumerator KnockedDown()
    {
        _knocked = true;
        _agent.isStopped = true;
        _agent.enabled = false;
        transform.Rotate(0f, 0f, 90f);
        yield return new WaitForSeconds(respawnDelay);

        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        _agent.enabled = true;
        Vector3 spot = _startPos + Random.insideUnitSphere * 8f;
        if (NavMesh.SamplePosition(spot, out NavMeshHit hit, 8f, NavMesh.AllAreas))
            _agent.Warp(hit.position);
        _knocked = false;
    }
}
