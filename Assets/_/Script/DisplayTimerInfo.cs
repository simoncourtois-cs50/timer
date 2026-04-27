using TMPro;
using UnityEngine;

public class DisplayTimerInfo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;

    private Timer _timer;

    private void Awake()
    {
        _timer = GetComponent<Timer>();
        _timer.PlayMode();
    }
    private void Update()
    {
        DisplayTimer();
    }
    private void DisplayTimer()
    {

        string timeText = $"Time : {_timer.GetTimeRounded()} s.";
        _timerText.text = timeText;
    }

}
