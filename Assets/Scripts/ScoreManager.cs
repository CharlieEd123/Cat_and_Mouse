using TMPro;
using UnityEngine;

/// <summary>
/// Keeps the score and shows it on screen.
/// Put this on the "GameManager" object (the same one as MouseGameOver) or on its own empty object.
/// There must be only ONE of these in the scene.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Tooltip("The on-screen text that shows the score (a TextMeshPro text on your Canvas).")]
    [SerializeField] private TMP_Text scoreText;

    [Tooltip("Text shown before the number, e.g. 'Cheese: '.")]
    [SerializeField] private string prefix = "Cheese: ";

    [Tooltip("OPTIONAL. Total cheese in the level. If > 0, the text shows '3 / 10'. Leave 0 to just show the count.")]
    [SerializeField] private int totalCheese = 0;

    public int Score { get; private set; }

    private void Awake()
    {
        Instance = this;
        Score = 0;           // a scene restart starts again from 0
        UpdateText();
    }

    public void AddPoint(int amount = 1)
    {
        Score += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText == null) return;
        scoreText.text = totalCheese > 0 ? prefix + Score + " / " + totalCheese : prefix + Score;
    }
}
