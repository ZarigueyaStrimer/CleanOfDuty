using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;
    public float gravity = -25f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("Camera")]
    public Transform cameraPivot;
    public float bobSpeed = 10f;
    public float bobAmount = 0.05f;
    public float moveShakeAmount = 0.03f;

    [Header("Advanced Camera Shake")]
    public float sideBobAmount = 0.04f;
    public float forwardBobAmount = 0.03f;
    public float cameraSmooth = 14f;

    [Header("Footsteps")]
    public AudioSource footstepAudio;
    public float stepInterval = 0.45f;

    [Header("Jump Sound")]
    public AudioSource jumpAudio;

    CharacterController controller;
    Vector3 velocity;

    bool isGrounded;
    bool wasGrounded;

    Vector3 camStartPos;
    float bobTimer;
    float stepTimer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        camStartPos = cameraPivot.localPosition;
        stepTimer = stepInterval;
    }

    void Update()
    {
        GroundCheck();

        // =====================
        // INPUT
        // =====================
        float x = 0f;
        float z = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed) x = -1f;
            if (Keyboard.current.dKey.isPressed) x = 1f;
            if (Keyboard.current.wKey.isPressed) z = 1f;
            if (Keyboard.current.sKey.isPressed) z = -1f;
        }

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        bool isMoving = move.magnitude > 0.1f;

        // =====================
        // SONIDO DE ATERRIZAJE
        // =====================
        bool justLanded = !wasGrounded && isGrounded;

        if (justLanded)
        {
            PlayFootstep();
            stepTimer = stepInterval;
        }

        // =====================
        // SALTO
        // =====================
        if (isGrounded)
        {
            if (velocity.y < 0)
                velocity.y = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                velocity.y = jumpForce;

                PlayJumpSound();
            }
        }

        // =====================
        // GRAVEDAD
        // =====================
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // =====================
        // CAMERA FX
        // =====================
        CameraMovement(isMoving);

        // =====================
        // FOOTSTEPS
        // =====================
        HandleFootsteps(isMoving);

        wasGrounded = isGrounded;
    }

    void GroundCheck()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayer);
    }

    // =====================
    // CAMERA FX
    // =====================
    void CameraMovement(bool isMoving)
    {
        Vector3 targetPos = camStartPos;

        if (isMoving && isGrounded)
        {
            bobTimer += Time.deltaTime * bobSpeed;

            float bobY = Mathf.Sin(bobTimer) * bobAmount;
            float bobX = Mathf.Cos(bobTimer * 0.5f) * sideBobAmount;
            float bobZ = Mathf.Sin(bobTimer * 0.75f) * forwardBobAmount;

            targetPos += new Vector3(bobX, bobY, bobZ);
        }
        else
        {
            bobTimer = 0;
        }

        cameraPivot.localPosition = Vector3.Lerp(
            cameraPivot.localPosition,
            targetPos,
            Time.deltaTime * cameraSmooth
        );
    }

    // =====================
    // FOOTSTEPS
    // =====================
    void HandleFootsteps(bool isMoving)
    {
        if (isMoving && isGrounded)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                PlayFootstep();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = stepInterval;
        }
    }

    void PlayFootstep()
    {
        if (footstepAudio == null) return;

        footstepAudio.pitch = Random.Range(0.95f, 1.05f);
        footstepAudio.Play();
    }

    void PlayJumpSound()
    {
        if (jumpAudio == null) return;

        jumpAudio.pitch = Random.Range(0.95f, 1.05f);
        jumpAudio.Play();
    }
}