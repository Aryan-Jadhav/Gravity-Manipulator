using UnityEngine;

public class FallDetector : MonoBehaviour
{
    [SerializeField] private float fallDistance = 10f;       // Distance below starting Y to trigger fall
    [SerializeField] private GameObject gameOverPanel;       
    [SerializeField] ThirdPersonController Tpc;
    [SerializeField] Gravity_Manipulator GM;
    [SerializeField] CameraController CC;

    private float fallThresholdY;
    private bool gameOverShown = false;

    void Start()
    {
        fallThresholdY = transform.position.y - fallDistance;
    }

    void Update()
    {
        if (transform.position.y < fallThresholdY && !gameOverShown)
        {
            ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Tpc.enabled = false;
        GM.enabled = false;
        CC.enabled = false;
        gameOverPanel.SetActive(true);
        gameOverShown = true;
    }
}