/**************************************************************
* This script is attached to the Game Manager.
* It tracks survival time and displays the player's score.
*
* Ethan
* December 9, 2026 v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private float elapsedTime;
    public static bool gameOver;
    private int score;
    public float scoreMultiplier = 10f;
    private Label scoreText;
    private Button restartButton;
    private bool restartReady;
    private bool isReloading;
    private AudioSource audioSource;

    private void Start()
    {
        gameOver = false;
        elapsedTime = 0f;
        score = 0;
        restartReady = false;
        isReloading = false;
        scoreText = uiDocument.rootVisualElement.Q<Label>("scoreLabel");
        scoreText.text = "Score: 0";
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
        audioSource = GetComponent<AudioSource>();
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.clicked -= ReloadScene;
    }

    private void Update()
    {
        Scorekeeper();
    }

    private void Scorekeeper()
    {
        if (gameOver)
        {
            RestartGame();
            return;
        }

        elapsedTime += Time.deltaTime;
        int nextScore = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        if (nextScore == score)
            return;

        score = nextScore;
        scoreText.text = "Score: " + score;
    }

    private void RestartGame()
    {
        if (restartReady)
            return;

        restartReady = true;
        restartButton.style.display = DisplayStyle.Flex;
        audioSource.Play();
    }

    private void ReloadScene()
    {
        if (!restartReady || isReloading)
            return;

        isReloading = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
