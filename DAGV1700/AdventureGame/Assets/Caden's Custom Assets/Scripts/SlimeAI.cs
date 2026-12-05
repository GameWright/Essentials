using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SlimeFollowPlayer2D : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform homePoint;
    [SerializeField, Min(0f)] private float aggroRadius = 4f;
    [SerializeField, Min(0.05f)] private float repathInterval = 0.15f;
    [SerializeField, Min(0.1f)] private float sampleRadius = 2f;

    private NavMeshAgent agent;
    private Vector3 homePosition;
    private float nextRepathTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // Settings for a 2D XY-plane setup.
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.baseOffset = 0f;

        Vector3 requestedHome = homePoint != null
            ? homePoint.position
            : transform.position;

        homePosition = NavMesh.SamplePosition(
            requestedHome, out NavMeshHit homeHit, sampleRadius, agent.areaMask)
            ? homeHit.position
            : requestedHome;
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh || Time.time < nextRepathTime)
            return;

        nextRepathTime = Time.time + repathInterval;

        // Measure distance on the XY gameplay plane, ignoring Z depth.
        Vector2 slimeXY = new Vector2(transform.position.x, transform.position.y);
        Vector2 playerXY = new Vector2(player.position.x, player.position.y);
        bool playerIsNearby =
            (playerXY - slimeXY).sqrMagnitude <= aggroRadius * aggroRadius;

        Vector3 destination = homePosition;

        if (playerIsNearby)
        {
            if (!NavMesh.SamplePosition(
                    player.position, out NavMeshHit playerHit,
                    sampleRadius, agent.areaMask))
            {
                return;
            }

            destination = playerHit.position;
        }

        agent.SetDestination(destination);
    }
}

