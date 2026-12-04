using System;
using UnityEngine;
using UnityEngine.Events;

public class TeleportNetwork : MonoBehaviour
{
    [Serializable]
    public class Edge
    {
        public string a;
        public string b;
    }

    [SerializeField] private string currentNode = "start";
    [SerializeField] private Edge[] edges = Array.Empty<Edge>();
    [SerializeField] private VRTeleportPoint[] points = Array.Empty<VRTeleportPoint>();
    public UnityEvent<string> onNodeChanged = new UnityEvent<string>();

    public string CurrentNode => currentNode;
    public VRTeleportPoint[] Points => points;

    private void Start()
    {
        RefreshMarkers();
    }

    public bool CanTravelTo(string target)
    {
        if (target == currentNode)
            return false;
        foreach (var edge in edges)
            if ((edge.a == currentNode && edge.b == target) || (edge.b == currentNode && edge.a == target))
                return true;
        return false;
    }

    public void EnterNode(string target)
    {
        if (!CanTravelTo(target))
            return;
        currentNode = target;
        RefreshMarkers();
        onNodeChanged?.Invoke(currentNode);
    }

    public void RefreshMarkers()
    {
        foreach (var point in points)
        {
            if (point == null)
                continue;
            bool visible = point.IsAvailable;
            // Keep receiver roots alive for the stock reticle's required OnPointerExit.
            foreach (var targetRenderer in point.GetComponentsInChildren<Renderer>(true))
                targetRenderer.enabled = visible;
            foreach (var targetCollider in point.GetComponentsInChildren<Collider>(true))
                targetCollider.enabled = visible;
        }
    }
}
