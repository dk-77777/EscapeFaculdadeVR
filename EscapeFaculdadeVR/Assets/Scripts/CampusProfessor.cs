using UnityEngine;

public class CampusProfessor : MonoBehaviour
{
    public enum Phase { Inactive, Patrol, Alert, Pursuit, Return, Finished }

    [SerializeField] private Transform model;
    [SerializeField] private Transform player;
    [SerializeField] private GameManager manager;
    [SerializeField] private CampusLighting lighting;
    [SerializeField] private VRGazeInteractor gaze;
    [SerializeField] private TeleportNetwork network;
    [SerializeField] private VRTeleportPoint[] route;
    [SerializeField] private LayerMask geometry;
    [SerializeField] private AudioOneShot stepA;
    [SerializeField] private AudioOneShot stepB;
    [SerializeField] private float warningSeconds = 6f;
    [SerializeField] private float teleportGrace = 6f;
    [SerializeField] private float patrolSpeed = .76f;
    [SerializeField] private float pursuitSpeed = 1.1f;

    private bool huntEnabled = true;
    private int playerNode = -1;
    // Stops are corridor junctions. The rooms themselves stay safe.
    private static readonly int[] Rounds = { 4, 2, 3, 1, 3, 2, 4, 3, 1, 2 };
    private int visit;
    private enum Leg { Approach, Inspect, Rejoin }
    private Leg leg;
    private Transform shadow;
    private static readonly int PortraitSpace = Shader.PropertyToID("_VigiaLocal");
    private float graceUntil;
    private float alertUntil;
    private float nextPatrolAt;
    private float distanceSinceStep;
    private float gait;
    private bool alternateStep;
    private ProfessorGait characterGait;

    public Phase CurrentPhase { get; private set; }
    public bool SeesPlayer => playerNode >= 0 &&
        !(manager.HasAllCards && (network.CurrentNode == "hall" || network.CurrentNode == "refeitorio_hub")) &&
        PlayerInRange(5.6f) &&
        HasClearSight(player.position);

    private void Awake()
    {
        shadow = model.Find("ContatoPassos");
        characterGait = model.GetComponentInChildren<ProfessorGait>(true);
        model.gameObject.SetActive(false);
    }

    public void SetHuntEnabled(bool value)
    {
        huntEnabled = value;
        if (!value && CurrentPhase != Phase.Finished)
        {
            CurrentPhase = Phase.Inactive;
            model.gameObject.SetActive(false);
        }
    }

    public void StartAfterFirstCard()
    {
        if (!huntEnabled || manager.CollectedCards != 1 || CurrentPhase != Phase.Inactive)
            return;
        if (route == null || route.Length < 2)
            return;

        visit = 0;
        leg = Leg.Inspect;
        transform.position = PositionAt(PatrolTarget);
        nextPatrolAt = Time.time;
        OnNodeChanged(network.CurrentNode);
        model.gameObject.SetActive(true);
        CurrentPhase = Phase.Patrol;
    }

    public void OnNodeChanged(string node)
    {
        playerNode = -1;
        for (int i = 0; i < route.Length; i++)
        {
            if (route[i].NodeId == node)
            {
                playerNode = i;
                break;
            }
        }
        graceUntil = Time.time + Mathf.Max(teleportGrace, VRGazeInteractor.DwellSeconds + 3f);
        if (CurrentPhase == Phase.Alert || CurrentPhase == Phase.Pursuit)
            ReturnToPatrol();
    }

    public void Finish()
    {
        CurrentPhase = Phase.Finished;
        model.gameObject.SetActive(false);
    }

    public bool HasClearSight(Vector3 target)
    {
        return !Physics.Linecast(transform.position + Vector3.up * 1.32f, target,
            geometry, QueryTriggerInteraction.Ignore);
    }

    private void TickHunt()
    {
        if (CurrentPhase == Phase.Inactive || CurrentPhase == Phase.Finished || manager.IsGameplaySuspended)
            return;

        bool visible = SeesPlayer;
        if (CurrentPhase == Phase.Patrol)
        {
            if (visible && Time.time >= graceUntil)
            {
                CurrentPhase = Phase.Alert;
                // Even at close range, allow time to choose a route and hold the gaze.
                alertUntil = Time.time + Mathf.Max(warningSeconds, VRGazeInteractor.DwellSeconds + 3f);
                lighting.SetAlert();
                gaze.SetFeedback("O professor avistou você. Use o retículo para entrar em uma sala.");
            }
            else if (Time.time >= nextPatrolAt)
            {
                Patrol();
            }
        }
        else if (CurrentPhase == Phase.Return)
        {
            if (Time.time >= nextPatrolAt)
                CurrentPhase = Phase.Patrol;
        }
        else if (!visible)
        {
            ReturnToPatrol();
        }
        else if (CurrentPhase == Phase.Alert)
        {
            Vector3 facing = player.position - transform.position;
            facing.y = 0;
            if (facing.sqrMagnitude > .001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(facing), 220f * Time.deltaTime);
            if (Time.time >= alertUntil && Time.time >= graceUntil)
                CurrentPhase = Phase.Pursuit;
        }
        else if (Time.time >= graceUntil)
        {
            // Finishing a valid teleport has priority over a grab, even at arm's length.
            if (gaze.Focused is VRTeleportPoint point && point.IsAvailable &&
                gaze.FocusAvailable && gaze.DwellProgress > 0f)
                return;
            if (PlayerInRange(.88f))
                manager.GameOver();
            else if (!MoveAlongRoute(playerNode, pursuitSpeed))
                ReturnToPatrol();
        }
    }

    private void ReturnToPatrol()
    {
        CurrentPhase = Phase.Return;
        lighting.SetSuspense();
        NextStop();
        nextPatrolAt = Time.time + 1.2f;
    }

    private int PatrolTarget => Mathf.Min(Rounds[visit], Mathf.Max(0,route.Length - 2));

    private void NextStop()
    {
        visit = (visit + 1) % Rounds.Length;
        leg = Leg.Approach;
    }

    private void Patrol()
    {
        int index = PatrolTarget;
        string junction = route[index].NodeId;
        float side = junction == "lab_hub" || junction == "professor_hub" ? -1.35f : 1.35f;
        if (MoveAlongRoute(index, patrolSpeed, leg == Leg.Inspect ? side : 0f))
            return;

        if (leg == Leg.Approach)
            leg = Leg.Inspect;
        else if (leg == Leg.Inspect)
        {
            leg = Leg.Rejoin;
            nextPatrolAt = Time.time + 1.25f;
        }
        else
            NextStop();
    }

    private void LateUpdate()
    {
        // Read this frame's gaze and completed teleports before resolving a capture.
        TickHunt();
        if (!model.gameObject.activeSelf) return;
        // Single pursuer. Keep the projected portrait in character space as he turns.
        Shader.SetGlobalMatrix(PortraitSpace, transform.worldToLocalMatrix);
        if (shadow == null) return;
        Vector3 away = transform.position - player.position;
        away.y = 0;
        if (away.sqrMagnitude < .01f) return;
        away.Normalize();
        shadow.rotation = Quaternion.LookRotation(Vector3.down, away);
        shadow.position = transform.position + Vector3.up * .009f + away * .33f;
        shadow.localScale = new Vector3(.82f, 1.76f, 1f);
    }

    private bool PlayerInRange(float meters)
    {
        Vector3 offset = player.position - transform.position;
        offset.y = 0;
        return offset.sqrMagnitude <= meters * meters;
    }

    private Vector3 PositionAt(int index)
    {
        Vector3 position = route[index].Destination.position;
        position.y = 0;
        return position;
    }

    private bool MoveAlongRoute(int index, float speed, float lateral = 0f)
    {
        Vector3 position = transform.position;
        Vector3 end = PositionAt(index) + Vector3.right * lateral;
        if ((end - position).sqrMagnitude < .0001f)
            return false;

        // The marked corridor route is ordered by Z. Reaching one point at a time
        // keeps the actor on the approved segments while targets change.
        Vector3 next = end;
        int direction = end.z > position.z ? 1 : -1;
        for (int i = index - direction; i >= 0 && i < route.Length; i -= direction)
        {
            Vector3 point = PositionAt(i);
            if ((point.z - position.z) * direction <= .01f)
                break;
            next = point;
        }

        Vector3 delta = Vector3.MoveTowards(position, next, speed * Time.deltaTime) - position;
        float distance = delta.magnitude;
        if (distance <= .00001f)
            return true;
        Vector3 heading = delta / distance;
        if (CurrentPhase == Phase.Patrol && playerNode >= 0 && PlayerInRange(1.55f))
        {
            Vector3 towardsPlayer = player.position - position;
            towardsPlayer.y = 0;
            if (towardsPlayer.sqrMagnitude < .01f || Vector3.Dot(heading,towardsPlayer) > .01f)
            {
                // Bypass the occupied junction instead of pacing back and forth on its edge.
                if (Mathf.Abs(towardsPlayer.x) < 1.05f)
                    heading = Vector3.right * (towardsPlayer.x < 0 ? 1 : -1);
                else if (Mathf.Abs(end.z - player.position.z) < 1.55f)
                {
                    NextStop();
                    return true;
                }
                else
                    heading = Vector3.forward * direction;
                delta = heading * distance;
            }
        }
        if (Physics.CapsuleCast(position + Vector3.up * .35f, position + Vector3.up * 1.36f,
            .23f, heading, distance + .02f, geometry, QueryTriggerInteraction.Ignore))
            return false;

        transform.position += delta;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(heading),
            Time.deltaTime * 250f);
        if (characterGait != null)
        {
            characterGait.Advance(distance);
        }
        else
        {
            gait += distance * 9f;
            model.localPosition = Vector3.up * (.018f * Mathf.Abs(Mathf.Sin(gait)));
        }
        distanceSinceStep += distance;
        if (distanceSinceStep >= .64f)
        {
            distanceSinceStep -= .64f;
            (alternateStep ? stepA : stepB).Play();
            alternateStep = !alternateStep;
        }
        return true;
    }
}
