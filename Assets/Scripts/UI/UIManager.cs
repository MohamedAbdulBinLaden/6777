using UnityEngine;
using VoxelCraft.Player;

namespace VoxelCraft.UI
{
    /// <summary>
    /// Manages all UI elements
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Inventory playerInventory;
        [SerializeField] private bool showDebugInfo = true;

        private float fpsTimer = 0f;
        private int fpsCount = 0;
        private float fps = 0f;

        private void Update()
        {
            UpdateFPS();
        }

        private void UpdateFPS()
        {
            fpsTimer += Time.deltaTime;
            fpsCount++;

            if (fpsTimer >= 1f)
            {
                fps = fpsCount / fpsTimer;
                fpsTimer = 0f;
                fpsCount = 0;
            }
        }

        private void OnGUI()
        {
            if (showDebugInfo)
            {
                GUI.Label(new Rect(10, 10, 200, 20), $"FPS: {fps:F2}");
                GUI.Label(new Rect(10, 30, 200, 20), $"Position: {PlayerController.GetInstance()?.transform.position}");
            }
        }
    }
}
