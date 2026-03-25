using UnityEngine;
using UnityEngine.AI;


public class NPCMovement : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    public Transform target;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            navMeshAgent.SetDestination(target.position);
        }

        
        
    }
}
