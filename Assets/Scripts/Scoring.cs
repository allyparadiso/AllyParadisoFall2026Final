using System.Collections.Generic;
using UnityEngine;

public class Scoring : MonoBehaviour
{
    public CharacterController _controller;
    public PlayerController player;
    private UIManager uiManager;
    private bool isGrinding;

    public bool isGrounded;
    private float baseGrindScore = 100;
    public float currentGrindPoints = 0f;
    public enum GrindState { None, Beginning, Grind, End }
    public GrindState currentGrindState = GrindState.None;

    private Transform rail;
    private Vector3 pointA;
    private Vector3 pointB;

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
        isGrounded = _controller.isGrounded;
    }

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

        if (currentGrindState != GrindState.None)
        {
            player.currentTrickState = PlayerController.TrickState.Grinding;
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
                
                SetGrindState(GrindState.Grind);
                break;

            case GrindState.Grind:
                Debug.Log("Grinding");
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

    private void ToggleMovement(bool enable)
    {
        if (_controller != null)
        {
            _controller.enabled = enable;
        }
    }

    public void GrindScore()
    {
        float points = baseGrindScore * Time.deltaTime;
        currentGrindPoints += points;

        if (uiManager != null)
        {
            uiManager.UpdateLiveTrick($"Grind +{Mathf.RoundToInt(currentGrindPoints)}");
        }
    }
}