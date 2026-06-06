using UnityEngine;
using UnityEngine.AI;

public class ChanclaTrigger : MonoBehaviour
{
    public float lifetime = 0.2f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("enemy") &&
            other.gameObject.layer != LayerMask.NameToLayer("enemy"))
            return;

        Debug.Log("💥 HIT ENEMY: " + other.name);

        EnemyAIReal enemy = other.GetComponentInParent<EnemyAIReal>();
        if (enemy == null)
        {
            Debug.Log("❌ No EnemyAIReal found");
            return;
        }

        Vector3 bestExit = FindBestExit(enemy.transform.position);

        if (bestExit != Vector3.zero)
        {
            Debug.Log("🚪 Sending enemy to: " + bestExit);
            enemy.FleeTo(bestExit);
        }
        else
        {
            Debug.Log("❌ No valid exit found");
        }
    }

    Vector3 FindBestExit(Vector3 enemyPos)
    {
        GameObject[] exits = GameObject.FindGameObjectsWithTag("Exit");

        Vector3 best = Vector3.zero;
        float bestCost = Mathf.Infinity;

        NavMeshPath path = new NavMeshPath();

        foreach (GameObject e in exits)
        {
            Vector3 targetPos = e.transform.position;

            if (!NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                continue;

            targetPos = hit.position;

            if (NavMesh.CalculatePath(enemyPos, targetPos, NavMesh.AllAreas, path))
            {
                if (path.status != NavMeshPathStatus.PathComplete)
                    continue;

                float cost = GetPathLength(path);

                Debug.Log("➡️ Exit " + e.name + " cost: " + cost);

                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = targetPos;
                }
            }
        }

        return best;
    }

    float GetPathLength(NavMeshPath path)
    {
        float length = 0f;

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            length += Vector3.Distance(path.corners[i], path.corners[i + 1]);
        }

        return length;
    }
}