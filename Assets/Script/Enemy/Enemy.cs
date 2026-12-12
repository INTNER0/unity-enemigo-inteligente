using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum State { Patrol, Chase, Return }
    public enum AbandonCondition { DistanceToPlayer, DistanceToPatrolSegment, DistanceToLastPatrolPosition }

    [SerializeField] private Transform posA;
    [SerializeField] private Transform posB;
    [SerializeField] private float speed = 3f;

    [SerializeField] private Transform targetCharacter;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float minDistnce = 1.5f;

    [SerializeField] private float viewAngle = 90f;
    [SerializeField] private float detectionDistance = 8f;

    [SerializeField] private AbandonCondition abandonCondition = AbandonCondition.DistanceToPatrolSegment;
    [SerializeField] private float abandonDistance = 10f;

    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private State currentState = State.Patrol;

    private Vector3 target;
    private Vector3 lastPatrolPosition;
    private Vector3 returnPoint;

    void Start()
    {
        target = Flat(posB.position);
        currentState = State.Patrol;
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Patrol:
                if (Looking())
                {
                    lastPatrolPosition = transform.position;
                    ChangeState(State.Chase);
                    break;
                }
                PingPong();
                break;

            case State.Chase:
                if (ShouldAbandon())
                {
                    returnPoint = ClosestPointOnSegment(transform.position, Flat(posA.position), Flat(posB.position));
                    ChangeState(State.Return);
                    break;
                }
                Follower();
                break;

            case State.Return:
                ReturnToPatrol();
                break;
        }
    }

    private void PingPong()
    {
        Vector3 previous = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        FaceDirection(transform.position - previous);

        Vector3 goals = target - transform.position;
        if (goals.sqrMagnitude < .001f)
            target = (target == Flat(posB.position)) ? Flat(posA.position) : Flat(posB.position);
    }

    private void Follower()
    {
        if (targetCharacter == null) return;

        Vector3 characterPos = Flat(targetCharacter.position);
        Vector3 direction = characterPos - transform.position;
        FaceDirection(direction);

        if (direction.sqrMagnitude > minDistnce * minDistnce)
        {
            transform.position = Vector3.MoveTowards(transform.position, characterPos, chaseSpeed * Time.deltaTime);
        }
    }

    private bool Looking()
    {
        if (targetCharacter == null) return false;

        Vector3 toCharacter = Flat(targetCharacter.position) - transform.position;
        float sqrDistance = toCharacter.sqrMagnitude;

        if (sqrDistance < 0.0001f) return true;
        if (sqrDistance > detectionDistance * detectionDistance) return false;

        Vector3 dirToCharacter = toCharacter.normalized;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        float dot = Vector3.Dot(forward, dirToCharacter);
        float threshold = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
        return dot >= threshold;
    }

    private bool ShouldAbandon()
    {
        if (targetCharacter == null) return true;

        float sqrX = abandonDistance * abandonDistance;

        if (abandonCondition == AbandonCondition.DistanceToPlayer)
            return (Flat(targetCharacter.position) - transform.position).sqrMagnitude > sqrX;

        if (abandonCondition == AbandonCondition.DistanceToPatrolSegment)
        {
            Vector3 closest = ClosestPointOnSegment(transform.position, Flat(posA.position), Flat(posB.position));
            return (transform.position - closest).sqrMagnitude > sqrX;
        }

        return (transform.position - lastPatrolPosition).sqrMagnitude > sqrX;
    }

    private void ReturnToPatrol()
    {
        Vector3 previous = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, returnPoint, speed * Time.deltaTime);
        FaceDirection(transform.position - previous);

        if ((returnPoint - transform.position).sqrMagnitude < .001f)
        {
            Vector3 a = Flat(posA.position);
            Vector3 b = Flat(posB.position);
            target = ((a - transform.position).sqrMagnitude > (b - transform.position).sqrMagnitude) ? a : b;
            ChangeState(State.Patrol);
        }
    }

    private Vector3 ClosestPointOnSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
        return a + ab * t;
    }

    private Vector3 Flat(Vector3 p)
    {
        return new Vector3(p.x, transform.position.y, p.z);
    }

    private void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.000001f) return;
        Quaternion look = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, rotationSpeed * Time.deltaTime);
    }

    private void ChangeState(State newState)
    {
        Debug.Log(currentState + " -> " + newState);
        currentState = newState;
    }

    void OnDrawGizmos()
    {
        if (posA != null && posB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(posA.position, posB.position);
        }

        Gizmos.color = Color.green;
        Vector3 left = Quaternion.Euler(0, -viewAngle / 2, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle / 2, 0) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + left * detectionDistance);
        Gizmos.DrawLine(transform.position, transform.position + right * detectionDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistnce);
    }
}
