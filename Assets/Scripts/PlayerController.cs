using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float maxSpeed = 16f;
    [SerializeField] private float rollingFriction = 2.5f;
    [SerializeField] private float turnSpeed = 110f;
    [SerializeField] private float deceleration = 15f;
    private float moveSpeed = 5f;
    private float jumpForce = 0.25f;
    private float gravity = -9.8f;
    public GameManager gameManager;

    public enum TrickState { Moving, Grinding }
    public TrickState currentTrickState;

    public Transform cameraTarget;
    public Camera mainCamera;
    public Transform cameraPivot;
    private CharacterController _controller;
    private Vector2 _moveInput;

    private float _currentSpeed;
    private float _verticalVelocity;
    private bool isGrounded;

    [SerializeField] private AudioClip movementClip;
    [SerializeField] private AudioClip grindingClip;
    private AudioSource audioSource;

    public Juice juice;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        currentTrickState = TrickState.Moving;
    }

    private void Update()
    {
        if (gameManager.won == true)
        {
            StopLoop();
        }
        if (currentTrickState == TrickState.Moving && gameManager.won == false)
        {
            Movement();
            PlayLoop(movementClip);
            juice.StopGrindSpark();
        }
        else if (currentTrickState == TrickState.Grinding && gameManager.won == false)
        {
            juice.ActivateGrindSpark();
            PlayLoop(grindingClip);
        }
    }

    private void PlayLoop(AudioClip clip)
    {
        if (audioSource.clip == clip && audioSource.isPlaying)
        {
            return;
        }

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    private void StopLoop()
    {
        if (!audioSource.isPlaying && audioSource.clip == null) return;
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (currentTrickState == TrickState.Moving)
        {
            _moveInput = context.ReadValue<Vector2>();
        }
        
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && _controller.isGrounded)
        {
            _verticalVelocity = Mathf.Sqrt(jumpForce * -2f * gravity);
        }
    }

    private void Movement()
    {
        
        if (isGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = -2;
        }
        _verticalVelocity += gravity * Time.deltaTime;

        if (isGrounded)
        {
            if (_moveInput.y > 0.05f)
            {
                _currentSpeed += _moveInput.y * acceleration * Time.deltaTime;
            }
            else if (_moveInput.y < -0.05f)
            {
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0, deceleration * Time.deltaTime);
            }
            else
            {
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, rollingFriction * Time.deltaTime);
            }
        }

        _currentSpeed = Mathf.Clamp(_currentSpeed, 0, maxSpeed);

        if (Mathf.Abs(_moveInput.x) > 0.05f)
        {
            float activeTurnSpeed = isGrounded ? turnSpeed : turnSpeed * 0.7f;

            float moveFactor = isGrounded ? Mathf.Clamp01(_currentSpeed / 2f) : 1f;

            float turnAmount = _moveInput.x * activeTurnSpeed * moveFactor * Time.deltaTime;
            transform.Rotate(0f, turnAmount, 0f);
        }

        Vector3 moveVelocity = transform.forward * turnSpeed;
        moveVelocity.y = _verticalVelocity;

        Vector3 forwardVector = mainCamera.transform.forward;

        Vector3 rightVector = mainCamera.transform.right;
        Vector3 moveDirection = forwardVector * _moveInput.y + rightVector * _moveInput.x;

        moveDirection.y = _verticalVelocity;

        _controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}
