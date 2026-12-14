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
    [SerializeField] private float warningSeconds = 1.8f;
    [SerializeField] private float teleportGrace = 3.5f;
    [SerializeField] private float patrolSpeed = .9f;
    [SerializeField] private float pursuitSpeed = 1.55f;

    private bool huntEnabled = true;
    private int playerNode = -1;
    private int patrolTarget;
    private float graceUntil;
    private float alertUntil;
    private float nextPatrolAt;
    private float distanceSinceStep;
    private float gait;
    private bool alternateStep;
    private ProfessorGait characterGait;

    public Phase CurrentPhase { get; private set; }
    public bool SeesPlayer => playerNode >= 0 && PlayerInRange(7.5f) &&
        HasClearSight(player.position);

    private void Awake()
    {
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

        transform.position = PositionAt(route.Length - 1);
        patrolTarget = 1;
        nextPatrolAt = Time.time + 2f;
        OnNodeChanged(network.CurrentNode);
        graceUntil = Time.time + 5f;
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
        graceUntil = Time.time + teleportGrace;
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

    private void Update()
    {
        if (CurrentPhase == Phase.Inactive || CurrentPhase == Phase.Finished || manager.IsGameplaySuspended)
            return;

        bool visible = SeesPlayer && !(network.CurrentNode == "hall" && manager.HasAllCards);
        if (CurrentPhase == Phase.Patrol)
        {
            if (visible && Time.time >= graceUntil)
            {
                CurrentPhase = Phase.Alert;
                // Even at close range, allow time to choose a route and hold the gaze.
                alertUntil = Time.time + Mathf.Max(warningSeconds, VRGazeInteractor.DwellSeconds + 1.25f);
                lighting.SetAlert();
                gaze.SetFeedback("O professor avistou você. Use o retículo para entrar em uma sala.");
            }
            else if (Time.time >= nextPatrolAt && !MoveAlongRoute(patrolTarget, patrolSpeed))
            {
                patrolTarget = patrolTarget == 1 ? route.Length - 1 : 1;
                nextPatrolAt = Time.time + 1.6f;
            }
        }
        else if (CurrentPhase == Phase.Return)
        {
            if (!MoveAlongRoute(route.Length - 1, patrolSpeed))
            {
                CurrentPhase = Phase.Patrol;
                graceUntil = Mathf.Max(graceUntil, Time.time + 2.2f);
                patrolTarget = 1;
                nextPatrolAt = Time.time + 1.8f;
            }
        }
        else if (!visible)
        {
            ReturnToPatrol();
        }
        else if (CurrentPhase == Phase.Alert)
        {
            if (Time.time >= alertUntil && Time.time >= graceUntil)
                CurrentPhase = Phase.Pursuit;
        }
        else if (Time.time >= graceUntil)
        {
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

    private bool MoveAlongRoute(int index, float speed)
    {
        Vector3 position = transform.position;
        Vector3 end = PositionAt(index);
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
