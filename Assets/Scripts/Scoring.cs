using System.Buffers.Text;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UIElements;

public class Scoring : MonoBehaviour
{
    private CharacterController _controller;
    private UIManager uiManager;
    private bool isGrinding;
    private bool isFlipping;
    private float flipDegrees;
    private float spinDegrees;
    private Vector3 lastForward;
    private Vector3 lastUp;
    private float landingTolerance = 45f;
    public bool isGrounded;
    public bool wasGrounded;
    private float airTime = 0;
    private float baseGrindScore = 100;
    private float baseAirScore = 50;
    private float baseFlipScore = 150;
    private float currentGrindPoints = 0f;
    private enum FlipState { None, Beginning, Flip, Land }
    private enum GrindState { None, Beginning, Grind, End }
    private FlipState currentFlipState = FlipState.None;
    private GrindState currentGrindState = GrindState.None;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        uiManager = UIManager.Instance;
        isGrinding = false;
        isFlipping = false;
        wasGrounded = _controller.isGrounded;
        isGrounded = true;
        lastForward = transform.forward;
        lastUp = transform.up;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void Update()
    {
        bool isGrounded = _controller.isGrounded;

        if (wasGrounded && !isGrounded && !isGrinding)
        {
            SetFlipState(FlipState.Beginning);
        }

        switch (currentFlipState)
        {
            case FlipState.Beginning:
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
                break;
            case FlipState.Flip:
                airTime += Time.deltaTime;
                TrackRotationChange();

                if (isGrounded && !isGrinding)
                {
                    SetFlipState(FlipState.Land);
                }
                break;
            case FlipState.Land:
                currentFlipState = FlipState.None;
                break;
        }

        switch (currentGrindState)
        {
            case GrindState.Grind:
                //lerp
                currentGrindState = GrindState.End;
                break;
        }
    }

    private void SetFlipState(FlipState nextState)
    {
        switch (nextState)
        {
            case FlipState.Beginning:
                isFlipping = false;
                flipDegrees = 0f;
                spinDegrees = 0f;
                airTime = 0f;
                lastForward = transform.forward;
                lastUp = transform.up;
                break;
            case FlipState.Flip:
                isFlipping = true;
                break;
            case FlipState.Land:
                AirScore();
                if (isFlipping)
                {
                    FlipScore();
                }
                isFlipping = false;
                flipDegrees = 0f;
                spinDegrees = 0f;
                airTime = 0f;
                break;
        }
    }

    private void SetGrindState(GrindState nextState)
    {
        currentGrindState = nextState;

        switch (nextState)
        {
            case GrindState.Beginning:
                isGrinding = true;
                if (currentFlipState == FlipState.Flip || currentFlipState == FlipState.Beginning)
                {
                    SetFlipState(FlipState.Land);
                }
                SetGrindState(GrindState.Grind);
                break;

            case GrindState.Grind:
                isGrinding = true;
                break;

            case GrindState.End:
                isGrinding = false;
                uiManager.AddScore(currentGrindPoints, "Grind");
                uiManager.ClearLiveTrick();
                currentGrindPoints = 0f;
                currentGrindState = GrindState.None;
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