using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    public LayerMask DetectionMask;

    public Transform Eyes; // Drag the "Eyes" child object here in the Inspector
    public float DetectionRange = 10f;
    public float DetectionAngle = 45f;
    public float ForgetTime = 100f; // How many seconds to remember after LOS is lost
    private float forgetTimer;

    private Transform target;
    bool isInVision, isInAttackRange, isNotHidden; 
    public bool IsPlayerDetected { get; private set; }

    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // 1. Calculate Detection logic as you already are...
        Vector3 directionToPlayer = (target.position - Eyes.position).normalized;
        float distanceToPlayer = Vector3.Distance(Eyes.position, target.position);
        float angleToPlayer = Vector3.Angle(Eyes.forward, directionToPlayer);

        isInAttackRange = distanceToPlayer < DetectionRange;
        isInVision = angleToPlayer < DetectionAngle;
        isNotHidden = false;

        if (Physics.Raycast(Eyes.position, directionToPlayer, out RaycastHit hit, DetectionRange, DetectionMask))
        {
            if (hit.transform.CompareTag("Player")) isNotHidden = true;
        }

        // 2. NEW: Memory Logic
        if (isInVision && isInAttackRange && isNotHidden)
        {
            // Player is actively seen! Refresh the timer.
            IsPlayerDetected = true;
            forgetTimer = ForgetTime;
            Debug.DrawLine(Eyes.position, target.position, Color.green);
        }
        else
        {
            // Player is NOT currently seen. Start the countdown.
            if (forgetTimer > 0)
            {
                forgetTimer -= Time.deltaTime;
                IsPlayerDetected = true; // Still "chasing" based on memory
                Debug.DrawLine(Eyes.position, target.position, Color.yellow); // Yellow = Searching/Remembering
            }
            else
            {
                IsPlayerDetected = false;
                Debug.DrawLine(Eyes.position, target.position, Color.red);
            }
        }
    }
}
