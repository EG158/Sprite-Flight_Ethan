/**************************************************************
* This script is attached to the Game Manager.
* It tracks survival time, saves the best score, and manages the round UI.
*
* Ethan
* December 9, 2026 v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    private const string BestScoreKey = "SpriteFlight.BestScore";

    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private PlayerController player;

    private float elapsedTime;
    public static bool gameOver;
    private int score;
    private int bestScore;
    public float scoreMultiplier = 10f;
    private VisualElement scoreHud;
    private Label flightHint;
    private VisualElement gameOverScreen;
    private Label scoreText;
    private Label finalScoreText;
    private Label finalBestScoreText;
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
        bestScore = PlayerPrefs.GetInt(BestScoreKey, 0);

        VisualElement root = uiDocument.rootVisualElement;
        scoreHud = root.Q("scoreHud");
        scoreText = root.Q<Label>("scoreLabel");
        scoreText.text = "Score: 0";
        root.Q<Label>("bestScoreLabel").text = "Best Score: " + bestScore;
        scoreHud.style.display = DisplayStyle.Flex;

        flightHint = root.Q<Label>("flightHint");
        flightHint.style.display = DisplayStyle.Flex;
        player.FirstThrust += HideFlightHint;

        gameOverScreen = root.Q("gameOverScreen");
        gameOverScreen.style.display = DisplayStyle.None;
        finalScoreText = root.Q<Label>("finalScoreLabel");
        finalBestScoreText = root.Q<Label>("finalBestScoreLabel");
        restartButton = root.Q<Button>("RestartButton");
        restartButton.clicked += ReloadScene;
        audioSource = GetComponent<AudioSource>();
    }

    private void OnDestroy()
    {
        if (player != null)
            player.FirstThrust -= HideFlightHint;

        if (restartButton != null)
            restartButton.clicked -= ReloadScene;
    }

    private void HideFlightHint()
    {
        flightHint.style.display = DisplayStyle.None;
    }

    private void Update()
    {
        if (gameOver)
        {
            ShowGameOver();
            return;
        }

        elapsedTime += Time.deltaTime;
        int nextScore = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        if (nextScore == score)
            return;

        score = nextScore;
        scoreText.text = "Score: " + score;
    }

    private void ShowGameOver()
    {
        if (restartReady)
            return;

        restartReady = true;
        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt(BestScoreKey, bestScore);
            PlayerPrefs.Save();
        }

        HideFlightHint();
        scoreHud.style.display = DisplayStyle.None;
        finalScoreText.text = "Final Score: " + score;
        finalBestScoreText.text = "Best Score: " + bestScore;
        gameOverScreen.style.display = DisplayStyle.Flex;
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
