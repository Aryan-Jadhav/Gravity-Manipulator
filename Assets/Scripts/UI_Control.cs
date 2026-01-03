using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Control : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float totalTime = 120f;
    
    [Header("Text Handler")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI endText;
    
    [Header("Scipts Handler")]
    [SerializeField] private ThirdPersonController Tpc;
    [SerializeField] private Gravity_Manipulator GM;
    [SerializeField] private CameraController CC;
    
    [Header("Panels Handler")]
    [SerializeField] private GameObject GOpanel;
    [SerializeField] private GameObject Wpanel;

    [Header("Postion Handler")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float fallThreshold = -40f;

    private int _score = 0;
    private float remainingTime;

    public void Addscore(int amount)
    {
        _score += amount;
        UpdateScore();
    }

    private void UpdateScore()
    {
        if (_score < 5)
        {
            scoreText.text = "Score: " + _score.ToString() + "/5";
        }
        else
        {
            Debug.Log("Victory");
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
            Tpc.enabled = false;
            GM.enabled = false;
            CC.enabled = false;
            Wpanel.SetActive(true);
        }
    }

    void Start()
    {
        remainingTime = totalTime;
        UpdateScore();
        GOpanel.SetActive(false);
        Wpanel.SetActive(false);
    }

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(remainingTime / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            timerText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
        }
        else
        {
            endText.text = "Time Up!!!\nGame Over";
            timerText.text = "Time: 00:00";
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
            Tpc.enabled = false;
            GM.enabled = false;
            CC.enabled = false;
            GOpanel.SetActive(true);
        }

        // Fall Detector Logic
        if (playerTransform.position.y < fallThreshold)
        {
            endText.text = "You Lost!!!\nGame Over";
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
            Tpc.enabled = false;
            GM.enabled = false;
            CC.enabled = false;
            GOpanel.SetActive(true);
        }
    }

    public void playagain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quit()
    {
        Application.Quit();
    }
}