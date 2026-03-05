using UnityEngine;
using UnityEngine.AI; // Required for NavMesh

public class Zombie : MonoBehaviour
{
    private EnemyBehaviour detector;
    private NavMeshAgent agent;
    private Transform target;

    public float ZombieSpeed = 2f;

    void Start()
    {
        detector = GetComponent<EnemyBehaviour>();
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;

        // Set the agent's speed to your zombie speed
        agent.speed = ZombieSpeed;
        agent.acceleration = 8f; // Makes them start moving quickly
        agent.angularSpeed = 120f; // How fast they turn
    }

    void Update()
    {
        if (detector.IsPlayerDetected)
        {
            // The agent handles the rotation and wall-avoidance automatically!
            agent.SetDestination(target.position);
            agent.isStopped = false;
        }
        else
        {
            // Stop the zombie if they lose the player
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }
}
