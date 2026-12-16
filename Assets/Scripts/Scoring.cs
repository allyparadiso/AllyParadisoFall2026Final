using System.Collections.Generic;
using UnityEngine;

public class Scoring : MonoBehaviour
{
    public CharacterController _controller;
    public PlayerController player;
    private UIManager uiManager;
    private bool isGrinding;
    private bool isFlipping;
    private float flipDegrees;
    private float spinDegrees;
    private Vector3 lastForward;
    private Vector3 lastUp;
    private float landingTolerance = 45f;
    public bool isGrounded;
    private float airTime = 0;
    private float baseGrindScore = 100;
    private float baseAirScore = 50;
    private float baseFlipScore = 150;
    public float currentGrindPoints = 0f;
    private enum FlipState { None, Beginning, Flip, Land }
    private enum GrindState { None, Beginning, Grind, End }
    private FlipState currentFlipState = FlipState.None;
    private GrindState currentGrindState = GrindState.None;

    public Transform rail;
    public Vector3 pointA;
    public Vector3 pointB;

    private float railLength;
    public float grindProgress;
    public float grindSpeed = 2f;
    public float grindCooldown = 10f;
    private float nextGrindTime = 0f;

    public List<Transform> railWaypoints = new List<Transform>();

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        uiManager = UIManager.Instance;
        isGrinding = false;
        isFlipping = false;
        isGrounded = _controller.isGrounded;
        lastForward = transform.forward;
        lastUp = transform.up;
    }

    // void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Ground"))
    //     {
    //         isGrounded = true;
    //     }
    // }

    // void OnCollisionExit(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Ground"))
    //     {
    //         isGrounded = false;
    //     }

    // }

    void OnTriggerEnter(Collider other)
    {
        if (isGrinding || Time.time < nextGrindTime) return;

        if (other.gameObject.CompareTag("Rail"))
        {
            
            rail = other.transform;

            railWaypoints.Clear();

            foreach (Transform child in rail)
            {
                railWaypoints.Add(child);
            }

            if (railWaypoints.Count >= 2)
            {
                Vector3 wp0 = railWaypoints[0].position;
                Vector3 wp1 = railWaypoints[1].position;

                Vector3 railDir = (wp1 - wp0).normalized;

                float alignment = Vector3.Dot(transform.forward, railDir);

                if (alignment >= 0)
                {
                    pointA = wp0;
                    pointB = wp1;
                }
                else
                {
                    pointA = wp1;
                    pointB = wp0;
                }

                Debug.Log($"{pointA}, {pointB}");

                railLength = Vector3.Distance(pointA, pointB);
                grindProgress = 0f;

                Vector3 startToEnd = pointB - pointA;
                railLength = startToEnd.magnitude;

                if (railLength <= 0.01f) return;

                Vector3 startToPlayer = transform.position - pointA;
                float distanceAlongRail = Mathf.Clamp(Vector3.Dot(startToPlayer, startToEnd.normalized), 0f, railLength);

                ToggleMovement(false);
                distanceAlongRail = Mathf.Clamp(distanceAlongRail, 0f, railLength);

                grindProgress = distanceAlongRail / railLength;
                transform.position = Vector3.Lerp(pointA, pointB, grindProgress);

                SetGrindState(GrindState.Beginning);
            }
            else
            {
                Debug.LogWarning("rail needs at least 2 waypoints");
            }
        }
    }

    void Update()
    {
        isGrounded = _controller.isGrounded;

        if (currentGrindState == GrindState.Grind)
        {
            grindProgress += (grindSpeed / railLength) * Time.deltaTime;
            transform.position = Vector3.Lerp(pointA, pointB, grindProgress);
            GrindScore();

            if (grindProgress >= 1f)
            {
                SetGrindState(GrindState.End);
            }
        }

        lastForward = transform.forward;
        lastUp = transform.up;

        // if (wasGrounded && !isGrounded && !isGrinding)
        // {
        //     SetFlipState(FlipState.Beginning);
        // }

        // if (grindProgress >= 1)
        // {
        //     ToggleMovement(true);
        //     SetGrindState(GrindState.End);
        // }

        if (currentGrindState != GrindState.None)
        {
            player.currentTrickState = PlayerController.TrickState.Grinding;
        }
    }

    private void SetFlipState(FlipState nextState)
    {
        switch (nextState)
        {
            case FlipState.Beginning:
                Debug.Log("Started flip");
                airTime += Time.deltaTime;
                TrackRotationChange();

                if (Mathf.Abs(flipDegrees) > 25f || Mathf.Abs(spinDegrees) > 25f)
                {
                    SetFlipState(FlipState.Flip);
                }
                else if (isGrounded && !isGrinding)
                {
                    SetFlipState(FlipState.Land);
                }
                isFlipping = false;
                flipDegrees = 0f;
                spinDegrees = 0f;
                airTime = 0f;
                lastForward = transform.forward;
                lastUp = transform.up;
                break;

            case FlipState.Flip:
                airTime += Time.deltaTime;
                TrackRotationChange();

                if (isGrounded && !isGrinding)
                {
                    SetFlipState(FlipState.Land);
                }
                isFlipping = true;
                break;

            case FlipState.Land:
                Debug.Log("Ended flip");
                AirScore();
                if (isFlipping)
                {
                    FlipScore();
                }
                isFlipping = false;
                flipDegrees = 0f;
                spinDegrees = 0f;
                airTime = 0f;
                currentFlipState = FlipState.None;
                break;
        }
    }

    private void SetGrindState(GrindState nextState)
    {
        currentGrindState = nextState;

        switch (nextState)
        {
            case GrindState.Beginning:
                Debug.Log("Start grind");
                isGrinding = true;
                GrindScore();
                if (currentFlipState == FlipState.Flip || currentFlipState == FlipState.Beginning)
                {
                    SetFlipState(FlipState.Land);
                }
                SetGrindState(GrindState.Grind);
                break;

            case GrindState.Grind:
                Debug.Log("Grinding");
                // grindProgress += (grindSpeed / railLength) * Time.deltaTime;
                // transform.position = Vector3.Lerp(pointA, pointB, grindProgress);
                // if (grindProgress >= 1)
                // {
                //     currentGrindState = GrindState.End;
                // }

                // currentGrindPoints = 100f;
                isGrinding = true;
                break;

            case GrindState.End:
                Debug.Log("Ended grind");
                isGrinding = false;
                nextGrindTime = Time.time + grindCooldown;
                ToggleMovement(true);

                if (uiManager != null)
                {
                    uiManager.AddScore(Mathf.RoundToInt(currentGrindPoints), "Grind");
                    uiManager.ClearLiveTrick();
                }
                
                railWaypoints.Clear();
                currentGrindPoints = 0f;
                grindProgress = 0f;
                SetGrindState(GrindState.None);
                break;
            case GrindState.None:
                player.currentTrickState = PlayerController.TrickState.Moving;
                break;

        }
    }

    private void TrackRotationChange()
    {   
        // front/back flips
        Vector3 currentPitch = Vector3.ProjectOnPlane(transform.forward, transform.right).normalized;
        Vector3 lastPitch = Vector3.ProjectOnPlane(lastForward, transform.right).normalized;

        if (currentPitch.sqrMagnitude > 0.001f && lastPitch.sqrMagnitude > 0.001f)
        {
            flipDegrees += Vector3.SignedAngle(lastPitch, currentPitch, transform.right);
        }

        // sideways spins
        Vector3 flatFwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 lastFlatFwd = Vector3.ProjectOnPlane(lastForward, Vector3.up).normalized;

        if (flatFwd.sqrMagnitude > 0.001f && lastFlatFwd.sqrMagnitude > 0.001f)
        {
            spinDegrees += Vector3.SignedAngle(lastFlatFwd, flatFwd, Vector3.up);
        }
    }

    private void ToggleMovement(bool enable)
    {
        if (_controller != null)
        {
            _controller.enabled = enable;
        }
    }

    public void AirScore()
    {
        if (airTime > 0.25f)
        {
            int points = Mathf.RoundToInt(airTime * baseAirScore);
            if (uiManager != null)
            {
                uiManager.AddScore(points, $"Air ({airTime:F1}s)");
            }

            Debug.Log("scored points");
        }
    }

    public void FlipScore()
    {
        float flipRemainder = Mathf.Abs(Mathf.DeltaAngle(flipDegrees, 0f));

        if (flipRemainder > landingTolerance)
        {
            if (uiManager != null)
            {
                uiManager.ShowTrickPopup("BAILED!", isBail: true);
            }
            return;
        }

        int completedFlips = Mathf.RoundToInt(Mathf.Abs(flipDegrees) / 360f);
        int completedSpins = Mathf.RoundToInt(Mathf.Abs(spinDegrees) / 180f);

        int totalFlipPoints = 0;
        string trickLabel = "";

        if (completedFlips > 0)
        {
            string flipDir = flipDegrees >= 0 ? "Frontflip" : "Backflip";
            totalFlipPoints += Mathf.RoundToInt(completedFlips * baseFlipScore);
            trickLabel += completedFlips > 1 ? $"{completedFlips}x {flipDir} " : $"{flipDir} ";
        }

        if (completedSpins > 0)
        {
            totalFlipPoints += Mathf.RoundToInt(completedSpins + baseFlipScore);
            trickLabel += $"{completedSpins * 180} Spin";
        }

        if (totalFlipPoints > 0 && uiManager != null)
        {
            uiManager.AddScore(totalFlipPoints, trickLabel.Trim());
        }
    }
    public void GrindScore()
    {
        float points = baseGrindScore * Time.deltaTime;
        currentGrindPoints += points;

        if (uiManager != null)
        {
            uiManager.UpdateLiveTrick($"Grind: +{Mathf.RoundToInt(currentGrindPoints)}");
        }
    }
}

// get forward of rail and player, get dot product 
// grinding states: beginning, grind, end
// can slide player along rail using lerp

/*
for lerp grinding, need to:
- transform of children objects within the rail
- if going from A to B, increase T positively, negatively if B to A

*/