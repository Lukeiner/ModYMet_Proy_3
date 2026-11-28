using UnityEngine;
using NavMeshPlus.Components;
[System.Serializable]
public class IniciarNavMesh : MonoBehaviour
{
    void Awake()
    {
        var surface = GetComponent<NavMeshSurface>();
        if (surface != null)
        {
            surface.BuildNavMesh();
        }
    }
}
