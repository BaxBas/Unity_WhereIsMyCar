using UnityEngine;
using UnityEngine.UI;

public class WinScript : MonoBehaviour
{
    public GameObjectsScript gameObjects;
    public TimerScript timer;          // assign your timer object
    public GameObject winScreen;
    public Text winTimeText;           // text on the win screen

    [Header("Testing")]
    public bool forceWin = false;
    [SerializeField] private bool hasWon = false;

    void Update()
    {
        if (forceWin && !hasWon)
            TriggerWin();
    }

    public void CheckWinCondition()
    {
        if (hasWon) return;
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

    void TriggerWin()
    {
        hasWon = true;

        if (timer != null)
        {
            timer.StopTimer();
            if (winTimeText != null)
                winTimeText.text = timer.GetFormattedTime();
        }

        Time.timeScale = 0f; // freeze game time

        if (winScreen != null) winScreen.SetActive(true);
    }
}