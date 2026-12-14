using System;
using System.Collections.Generic;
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
    private readonly List<Renderer> markerRenderers = new List<Renderer>();
    private readonly List<Collider> markerColliders = new List<Collider>();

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
        var manager = GameManager.Instance;
        if (manager != null && (manager.IsGameplaySuspended || manager.IsFinished))
            return;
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
            point.GetComponentsInChildren(true, markerRenderers);
            foreach (var targetRenderer in markerRenderers)
                targetRenderer.enabled = visible;
            point.GetComponentsInChildren(true, markerColliders);
            foreach (var targetCollider in markerColliders)
                targetCollider.enabled = visible;
        }
        markerRenderers.Clear();
        markerColliders.Clear();
    }
}
