using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
public class FixAgent2D : MonoBehaviour
{
    void Awake()
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }
}
