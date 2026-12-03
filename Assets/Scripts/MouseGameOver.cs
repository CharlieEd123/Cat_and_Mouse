using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// GAME OVER SCREEN for the cat and mouse game.
/// Put this on an empty GameObject called "GameManager".
///
/// Every frame it checks the mouse's HealthSO. When health reaches 0 it:
///   1. shows the Game Over panel,
///   2. switches off the mouse's controls and the cat (the scripts you list),
///   3. waits a few seconds (or waits for R, if you turn that on),
///   4. restarts the scene with the health refilled.
/// </summary>
public class MouseGameOver : MonoBehaviour
{
    [Header("Health")]
    [Tooltip("The mouse's HealthSO asset (the same one the cat's CatAI and the health bar use).")]
    [SerializeField] private HealthSO mouseHealth;

    [Header("Game over screen")]
    [Tooltip("A UI Panel with 'GAME OVER' text. Leave it switched OFF in the Hierarchy; the script turns it on.")]
    [SerializeField] private GameObject gameOverPanel;

    [Tooltip("ON: the screen stays until you press R. OFF: it restarts by itself after the delay.")]
    [SerializeField] private bool waitForRKey = false;

    [Tooltip("Seconds the GAME OVER screen shows before restarting (when Wait For R Key is off).")]
    [SerializeField] private float restartDelay = 3f;

    [Tooltip("OPTIONAL. Sound played when you lose.")]
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField, Range(0f, 1f)] private float soundVolume = 1f;

    [Tooltip("Scripts to switch off on game over (the mouse's Controller, MouseBlock, the CatAI...).")]
    [SerializeField] private MonoBehaviour[] disableOnGameOver;

    public bool IsGameOver { get; private set; }

    private float startHealth;

    private void Start()
    {
        Time.timeScale = 1f;

        // HealthSO keeps its value after Play ends, so a leftover 0 would be an instant game over.
        // If it starts at 0 or less, refill it to max.
        if (mouseHealth != null)
        {
            if (mouseHealth.currentHealth <= 0f)
                mouseHealth.currentHealth = mouseHealth.maxHealth;
            startHealth = mouseHealth.currentHealth;
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (IsGameOver || mouseHealth == null) return;
        if (ScoreManager.Instance != null && ScoreManager.Instance.HasWon) return;   // already won, ignore damage

        if (mouseHealth.currentHealth <= 0f)
            GameOver();
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        Debug.Log("GAME OVER");

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (gameOverSound != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position, soundVolume);

        foreach (MonoBehaviour script in disableOnGameOver)
            if (script != null) script.enabled = false;

        // Free the mouse cursor in case the game locks it.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(RestartRoutine());
    }

    private IEnumerator RestartRoutine()
    {
        if (waitForRKey)
        {
            while (Keyboard.current == null || !Keyboard.current.rKey.wasPressedThisFrame) yield return null;
        }
        else
        {
            yield return new WaitForSecondsRealtime(restartDelay);
        }

        // The HealthSO asset keeps its value between scene loads, so refill it first.
        if (mouseHealth != null) mouseHealth.currentHealth = startHealth;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook this to a UI Button's OnClick if you want a clickable "Restart" button.
    public void RestartNow()
    {
        if (mouseHealth != null) mouseHealth.currentHealth = startHealth;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}