using UnityEngine;

namespace VoxelCraft.Player
{
    /// <summary>
    /// Handles player camera and mouse look
    /// </summary>
    public class PlayerCamera : MonoBehaviour
    {
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private Transform playerBody;

        private float xRotation = 0f;

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            HandleMouseInput();
            HandleEscapeKey();
        }

        private void HandleMouseInput()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }

        private void HandleEscapeKey()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked 
                    ? CursorLockMode.None 
                    : CursorLockMode.Locked;
            }
        }
    }
}
