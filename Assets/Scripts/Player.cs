using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    public FixedJoystick joystick; // ✅ Changed from DynamicJoystick
    public float moveSpeed = 5f;

    public GameObject gameOverUI;
    public Button restartButton;
    public Button menuButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    public AudioClip deathSound;
    public AudioClip[] carrotCollectSounds;

    private int score = 0;
    private float hInput, vInput;
    private bool isDead = false;

    void Start()
    {
        isDead = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(false);
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() => RestartGame());
        }

        if (menuButton != null)
        {
            menuButton.gameObject.SetActive(false);
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(() => ReturnToMainMenu());
        }

        if (joystick != null)
            joystick.gameObject.SetActive(true);

        UpdateScoreUI();
        UpdateHighScoreUI();
    }

    void FixedUpdate()
    {
        if (isDead || joystick == null) return;

        hInput = joystick.Horizontal * moveSpeed;
        vInput = joystick.Vertical * moveSpeed;

        transform.Translate(hInput, vInput, 0);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Carrot"))
        {
            score++;
            UpdateScoreUI();

            if (carrotCollectSounds != null && carrotCollectSounds.Length > 0)
            {
                int index = Random.Range(0, carrotCollectSounds.Length);
                AudioSource.PlayClipAtPoint(carrotCollectSounds[index], transform.position);
            }

            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Stone"))
        {
            isDead = true;

            if (deathSound != null)
            {
                AudioSource.PlayClipAtPoint(deathSound, transform.position);
            }

            if (joystick != null)
                joystick.gameObject.SetActive(false);

            if (gameOverUI != null)
                gameOverUI.SetActive(true);

            if (restartButton != null)
                restartButton.gameObject.SetActive(true);

            if (menuButton != null)
                menuButton.gameObject.SetActive(true);

            SaveHighScore();
            UpdateHighScoreUI();

            Destroy(gameObject, 0.3f);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "High Score: " + highScore;
        }
    }

    void SaveHighScore()
    {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
