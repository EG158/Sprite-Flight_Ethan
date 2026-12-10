/**************************************************************
* This script is attached to the Game Manager.
* It tracks survival time and displays the player's score.
*
* Ethan
* December 9, 2026 v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private float elapsedTime;
    public static bool gameOver;
    private int score;
    public float scoreMultiplier = 10f;
    private Label scoreText;

    private void Start()
    {
        gameOver = false;
        elapsedTime = 0f;
        score = 0;
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        scoreText.text = "Score: 0";
    }

    private void Update()
    {
        Scorekeeper();
    }

    private void Scorekeeper()
    {
        if (gameOver)
            return;

        elapsedTime += Time.deltaTime;
        int nextScore = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        if (nextScore == score)
            return;

        score = nextScore;
        scoreText.text = "Score: " + score;
    }
}
