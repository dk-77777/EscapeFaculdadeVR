using UnityEngine;

public class VRTeleportPoint : VRInteractable
{
    [SerializeField] private Transform destination;
    [SerializeField] private DoorController requiredDoor;
    [SerializeField] private bool unlocked = true;
    [SerializeField] private float eyeHeight = 1.6f;
    [SerializeField] private float clearanceRadius = 0.18f;
    [SerializeField] private LayerMask blockingLayers = Physics.DefaultRaycastLayers;
    [SerializeField] private TeleportNetwork network;
    [SerializeField] private string nodeId;

    public Transform Destination => destination;
    public string NodeId => nodeId;
    public override bool IsAvailable => base.IsAvailable && unlocked && destination != null &&
        (requiredDoor == null || requiredDoor.IsOpen) && (network == null || network.CanTravelTo(nodeId));

    public void Unlock()
    {
        unlocked = true;
    }

    public void Lock()
    {
        unlocked = false;
    }

    protected override bool OnInteract(Transform player)
    {
        if (player == null || destination == null)
            return false;
        Vector3 target = destination.position;
        Vector3 lower = target - Vector3.up * (eyeHeight - 0.25f);
        Vector3 upper = target + Vector3.up * 0.05f;
        if (!Physics.Raycast(target, Vector3.down, out _, eyeHeight + 0.2f,
            blockingLayers, QueryTriggerInteraction.Ignore))
            return false;
        if (Physics.CheckCapsule(lower, upper, clearanceRadius, blockingLayers, QueryTriggerInteraction.Ignore))
            return false;
        if (Physics.Linecast(player.position, target, blockingLayers, QueryTriggerInteraction.Ignore))
            return false;
        player.position = target;
        if (network != null)
            network.EnterNode(nodeId);
        return true;
    }
}
