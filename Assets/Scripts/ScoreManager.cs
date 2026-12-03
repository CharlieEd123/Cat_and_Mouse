using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps the cheese score, shows it on screen, and shows the WIN screen when every cheese is collected.
/// Put this on the "GameManager" object (the same one as MouseGameOver). Only ONE per scene.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score")]
    [Tooltip("The on-screen text that shows the score (a TextMeshPro text on your Canvas).")]
    [SerializeField] private TMP_Text scoreText;

    [Tooltip("Text shown before the number, e.g. 'Cheese: '.")]
    [SerializeField] private string prefix = "Cheese: ";

    [Header("Win screen")]
    [Tooltip("A UI Panel with 'YOU WIN' text (and a Restart button if you like). Leave it switched OFF in the Hierarchy.")]
    [SerializeField] private GameObject winPanel;

    [Tooltip("OPTIONAL. Sound played when you win.")]
    [SerializeField] private AudioClip winSound;
    [SerializeField, Range(0f, 1f)] private float winSoundVolume = 1f;

    [Tooltip("Scripts to switch off when you win (the mouse's Player Movement Input, Mouse Block, the CatAI...).")]
    [SerializeField] private MonoBehaviour[] disableOnWin;

    [Tooltip("Press R to restart while the win screen is showing.")]
    [SerializeField] private bool restartWithRKey = true;

    public int Score { get; private set; }
    public int TotalCheese { get; private set; }
    public bool HasWon { get; private set; }

    private void Awake()
    {
        Instance = this;
        Score = 0;
        HasWon = false;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        // Count the cheeses in the scene automatically.
        TotalCheese = FindObjectsByType<CheesePickup>(FindObjectsSortMode.None).Length;

        if (winPanel != null) winPanel.SetActive(false);
        UpdateText();
    }

    private void Update()
    {
        if (HasWon && restartWithRKey && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            RestartNow();
    }

    public void AddPoint(int amount = 1)
    {
        if (HasWon) return;

        Score += amount;
        UpdateText();

        if (TotalCheese > 0 && Score >= TotalCheese)
            Win();
    }

    private void Win()
    {
        HasWon = true;
        Debug.Log("YOU WIN");

        if (winPanel != null) winPanel.SetActive(true);

        if (winSound != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(winSound, Camera.main.transform.position, winSoundVolume);

        foreach (MonoBehaviour script in disableOnWin)
            if (script != null) script.enabled = false;

        // Free the mouse cursor so the Restart button can be clicked.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Hook this to the win screen's Restart button (Button > OnClick).
    public void RestartNow()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateText()
    {
        if (scoreText == null) return;
        scoreText.text = TotalCheese > 0 ? prefix + Score + " / " + TotalCheese : prefix + Score;
    }
}