using UnityEngine;

[ExecuteAlways]
public class NodePath : MonoBehaviour
{
    public Transform[] nodes;

    public Vector3[] NodePositions
    {
        get
        {
            Vector3[] positions = new Vector3[nodes.Length];
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] != null)
                    positions[i] = nodes[i].position;
            }
            return positions;
        }
    }

    private void OnDrawGizmos()
    {
        if (nodes == null || nodes.Length < 2) return;
        Gizmos.color = Color.cyan;

        for (int i = 0; i < nodes.Length - 1; i++)
        {
            if (nodes[i] && nodes[i + 1])
                Gizmos.DrawLine(nodes[i].position, nodes[i + 1].position);
        }
    }
}
