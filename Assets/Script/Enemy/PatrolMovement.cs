using UnityEngine;

/// <summary>
/// Lives on the enemy prefab root. Moves the child "enemy" body between the
/// waypoints found under <see cref="wayPointParent"/> and can also walk the body
/// to an arbitrary point (used when the enemy returns after a chase).
/// </summary>
public class PatrolMovement : MonoBehaviour
{
    public GameObject wayPointParent;
    public GameObject enemy;
    public float moveSpeed = 2f;
    [Tooltip("How close (world units) counts as 'arrived' at a point.")]
    public float arriveDistance = 0.2f;
    private Transform[] patrolPoints = new Transform[0];
    private int currentPatrolIndex = 0;
    private Rigidbody2D rb;

    void Awake()
    {
        if (enemy == null)
        {
            Enemy childEnemy = GetComponentInChildren<Enemy>();
            if (childEnemy != null) enemy = childEnemy.gameObject;
        }

        if (enemy != null)
            rb = enemy.GetComponent<Rigidbody2D>();

        if (rb == null)
            Debug.LogError("PatrolMovement needs an enemy object with a Rigidbody2D.", this);

        if (wayPointParent == null)
        {
            Debug.LogError("PatrolMovement: wayPointParent is not assigned.", this);
            return;
        }

        patrolPoints = new Transform[wayPointParent.transform.childCount];
        for (int i = 0; i < patrolPoints.Length; i++)
            patrolPoints[i] = wayPointParent.transform.GetChild(i);
    }

    //<summary>Walk towards the current waypoint; advance to the next one on arrival
    public void PatrolMove()
    {
        if (rb == null || patrolPoints.Length == 0) return;

        bool shouldMoveToNextPoint = MoveTo(patrolPoints[currentPatrolIndex].position);
        if (shouldMoveToNextPoint)
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    // <summary>Walk towards a world point. Returns true once arrived (and stops).</summary>
    public bool MoveTo(Vector2 destination)
    {
        Vector2 toDestination = destination - rb.position;
        if (toDestination.magnitude <= arriveDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return true;
        }

        rb.linearVelocity = toDestination.normalized * moveSpeed;
        return false;
    }

    public void Stop()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}
