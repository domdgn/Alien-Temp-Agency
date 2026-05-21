using ProjectDawn.SplitScreen;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SimpleMove : MonoBehaviour
{
    public bool movementEnabled = true;

    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float stopLerpMulti = 8f;

    private PlayerAnimPlayer playerAnimPlayer;

    private Camera isoCam;
    private Vector2 move;
    private Rigidbody rb;
    private bool isGrounded;

    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float fallGravityMultiplier = 2f; 

    void Awake()
    {
        playerAnimPlayer = GetComponent<PlayerAnimPlayer>();
        var camm = FindFirstObjectByType<SplitScreenEffect>();
        if (camm != null) { isoCam = camm.GetComponent<Camera>(); }
        rb = GetComponent<Rigidbody>();
    }

    public void SetMoveVector(InputAction.CallbackContext ctx)
    {
        move = ctx.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && isGrounded && movementEnabled)
        {
            playerAnimPlayer.TriggerJump();

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    private void CheckGrounded()
    {
        Collider[] hits = Physics.OverlapSphere(groundCheck.position, 0.1f, groundLayer);
        isGrounded = hits.Length > 0;
    }

    Vector3 GetMoveDir()
    {
        Vector3 camForward = isoCam.transform.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = isoCam.transform.right;
        camRight.y = 0;
        camRight.Normalize();

        return camForward * move.y + camRight * move.x;
    }

    void FixedUpdate()
    {
        CalculateSpeed();

        if (!movementEnabled) return;

        CheckGrounded();

        Vector3 moveDir = GetMoveDir();
        if (moveDir.sqrMagnitude > 0.05f && movementEnabled)
        {
            moveDir.Normalize();

            Vector3 targetVel = moveDir * moveSpeed;
            rb.linearVelocity = new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z);

            rb.rotation = Quaternion.LookRotation(moveDir);
        }
        else
        {
            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            horizontalVel = Vector3.Lerp(horizontalVel, Vector3.zero, stopLerpMulti * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);
        }

        if (!isGrounded)
        {
            rb.AddForce(Physics.gravity * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
        }
    }

    void CalculateSpeed()
    {
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float currentSpeed = horizontalVel.magnitude;

        float animSpeed = Mathf.Clamp01(currentSpeed / moveSpeed);

        playerAnimPlayer.SetWalkAnimSpeed(animSpeed);
    }

}
