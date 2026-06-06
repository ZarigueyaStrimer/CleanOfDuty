using UnityEngine;
using UnityEngine.AI;

public class EnemyAIReal : MonoBehaviour
{
    public NavMeshAgent agent;

    bool isFleeing;
    Vector3 targetExit;

    void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        agent.isStopped = false;
    }

    public void FleeTo(Vector3 exitPosition)
    {
        Debug.Log("🏃 Enemy fleeing to: " + exitPosition);

        isFleeing = true;
        targetExit = exitPosition;

        agent.ResetPath();
        agent.isStopped = false;

        agent.speed = 5.5f;
        agent.acceleration = 20f;

        agent.SetDestination(exitPosition);
    }

    void Update()
    {
        if (!isFleeing) return;

        float dist = Vector3.Distance(transform.position, targetExit);

        if (dist <= 1.0f)
        {
            Debug.Log("🏁 Enemy reached exit → DESTROY");

            DirtManager.monstersLazing = Mathf.Max(0, DirtManager.monstersLazing - 1);
            DirtManager.PrintAll();

            Destroy(gameObject);
        }
    }
}