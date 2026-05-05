using UnityEngine;
using VoxelCraft.Core;

namespace VoxelCraft.Player
{
    /// <summary>
    /// Handles player movement and physics
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintSpeed = 10f;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float groundDrag = 5f;
        [SerializeField] private float airDrag = 2f;
        [SerializeField] private float groundDamping = 0.95f;

        private Rigidbody rb;
        private bool isGrounded = false;
        private Vector3 moveDirection;
        private float currentSpeed;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        private void Update()
        {
            HandleInput();
            UpdateDrag();
            SpeedControl();
        }

        private void FixedUpdate()
        {
            MovePlayer();
        }

        private void HandleInput()
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");

            moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

            currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                Jump();
            }
        }

        private void MovePlayer()
        {
            rb.AddForce(moveDirection.normalized * currentSpeed * 10f, ForceMode.Force);
            isGrounded = IsPlayerGrounded();
        }

        private void Jump()
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }

        private void UpdateDrag()
        {
            rb.drag = isGrounded ? groundDrag : airDrag;
        }

        private void SpeedControl()
        {
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

            if (flatVel.magnitude > currentSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * currentSpeed;
                rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
            }
        }

        private bool IsPlayerGrounded()
        {
            return Physics.Raycast(transform.position, Vector3.down, 0.2f);
        }
    }
}
