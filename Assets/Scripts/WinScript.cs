using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinScript : MonoBehaviour
{
    public GameObjectsScript gameObjects;
    public TimerScript timer;

    [Header("Hearts")]
    public Image[] hearts;
    public int maxLives = 3;
    [SerializeField] private int lives;

    [Header("Win screen")]
    public GameObject winScreen;
    public GameObject[] starResults;
    public Text winTimeText;

    [Header("Lose screen")]
    public GameObject loseScreen;
    public Text loseTimeText;
    public float loseScreenDelay = 0.3f;

    [Header("Testing")]
    public bool forceWin = false;
    [SerializeField] private bool gameEnded = false;


    void Start()
    {
        lives = maxLives;
        UpdateHearts();
    }

    void Update()
    {
        if (forceWin && !gameEnded)
            TriggerWin();
    }

    public void LoseHeart(GameObject destroyedCar)
    {
        if (gameEnded) return;

        lives = Mathf.Max(0, lives - 1);
        UpdateHearts();

        if (lives == 0)
        {
            gameEnded = true;
            StopTimer();
            StartCoroutine(ShowLoseAfterDestroyed(destroyedCar));
        }
        else
        {
            StartCoroutine(CheckWinAfterDestroyed(destroyedCar));
        }
    }

    IEnumerator ShowLoseAfterDestroyed(GameObject car)
    {
        yield return new WaitUntil(() => car == null);
        yield return new WaitForSecondsRealtime(loseScreenDelay);

        if (loseTimeText != null && timer != null)
            loseTimeText.text = "Laiks: " + timer.GetFormattedTime();

        Time.timeScale = 0f;
        if (loseScreen != null) loseScreen.SetActive(true);
    }

    IEnumerator CheckWinAfterDestroyed(GameObject car)
    {
        yield return new WaitUntil(() => car == null);
        yield return null;
        CheckWinCondition();
    }

    public void CheckWinCondition()
    {
        if (gameEnded) return;
        if (gameObjects == null || gameObjects.vehicleObjects == null) return;

        foreach (GameObject vehicle in gameObjects.vehicleObjects)
        {
            if (vehicle == null) continue;

            CarStateScript state = vehicle.GetComponent<CarStateScript>();
            if (state == null || !state.isPlaced)
                return;
        }

        TriggerWin();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = i < lives;
    }

    void TriggerWin()
    {
        gameEnded = true;
        StopTimer();

        if (winTimeText != null && timer != null)
            winTimeText.text = "Time: " + timer.GetFormattedTime();

        ShowStars();

        Time.timeScale = 0f;
        if (winScreen != null) winScreen.SetActive(true);
    }

    void ShowStars()
    {
        for (int i = 0; i < starResults.Length; i++)
            starResults[i].SetActive(i == lives - 1);
    }

    void TriggerLose()
    {
        gameEnded = true;
        StopTimer();

        if (loseTimeText != null && timer != null)
            loseTimeText.text = "Time: " + timer.GetFormattedTime();

        Time.timeScale = 0f;
        if (loseScreen != null) loseScreen.SetActive(true);
    }

    void StopTimer()
    {
        if (timer != null) timer.StopTimer();
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        GameObjectsScript.lastDragged = null;
        GameObjectsScript.isDragging = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}