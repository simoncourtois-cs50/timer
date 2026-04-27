using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayTimerInfo : MonoBehaviour
{

    // references to all text blocks in the example scene
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _timeStamps;
    [SerializeField] private TextMeshProUGUI _timeStatus;


    // list of time stamps if exists
    private List<float> _timeStampList;

    // strings that will be displayed in the scene
    private string _timeStampText;
    private string _statusText;

    // Reference to the timer script
    private Timer _timer;

    private void Awake()
    {
        _timer = GetComponent<Timer>();

        // start the timer at awake
        _timer.PlayMode();


        // trigger an event after 30 second (in this case see method below catchEventDelay)
        _timer.SetDelayToEvent(30f);

        // events listeners example
        _timer.OnTimeStampRecord += RegisterTimeStamps;
        _timer.OnTimerStart += CatchPlayMode;
        _timer.OnTimerReset += CatchResetMode;
        _timer.OnTimerPause += CatchPauseMode;
        _timer.OnEndDelay += CatchEventDelay;
    }
    private void Update()
    {
        DisplayTimer();
    }

    // Display all text updated
    private void DisplayTimer()
    {

        string timeText = $"Time : {_timer.GetTimeRounded()} s.";
        _timerText.text = timeText;
        _timeStamps.text = _timeStampText;
        _timeStatus.text = _statusText;

    }
    // GetStampList + record each line in a string
    private void RegisterTimeStamps()
    {
        _timeStampList = _timer.GetTimeStampsList();
        _statusText = "Register Timestamp";
        _timeStampText = "";
        for (int i = 0; i < _timeStampList.Count; i++)
        {
            _timeStampText += $"Time Stamp {i + 1} :  {_timeStampList[i]} s\n";
        }
    }

    // record status updated in string
    private void CatchPlayMode()
    {
        _statusText = "Play";
    }
    private void CatchPauseMode()
    {
        _statusText = "Pause";
    }
    private void CatchResetMode()
    {
        _statusText = "Reset";
    }
    private void CatchEventDelay()
    {
        _statusText = " POUF POUF EVENT DELAY";
    }

}
