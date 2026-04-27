using System;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
   
    // delay before trigger event (OnEndDelay)
    private float _delayToEvent;

    // current timer
    private float _currentTime;

    // Toggle Play/Pause Mode
    private bool _isPlaying;

    // List of timeStamps recorded
    private List<float> _timeStampsList = new List<float>();

    // Event invoke at timer start
    public event Action OnTimerStart;

    // Event invoke at timer Pause
    public event Action OnTimerPause;

    // Event invoke at timer reset
    public event Action OnTimerReset;

    // Event invoke at timeStamp Record
    public event Action OnTimeStampRecord;

    // Event invoke at the end of _delayToEvent
    public event Action OnEndDelay;
  
    #region Getters
    // getters

    // return current timer (float with 2 decimal)
    public float GetTimeRounded()
    {
        return (float)Math.Round(_currentTime, 2);
    }
    // return current timer (float not rounded)
    public float GetTime()
    {
        return (float)Math.Round(_currentTime, 2);
    }
    // return List of time Stamps recorded (List of float with 2 decimal)
    public List<float> GetTimeStampsList()
    {
        return _timeStampsList;
    }
    #endregion

    #region Void public Method

    // Start the timer or restart after pause
    public void PlayMode()
    {
        _isPlaying = true;
        OnTimerStart?.Invoke();
    }
    // Pause the timer
    public void PauseGame()
    {
        _isPlaying = false;
        OnTimerPause?.Invoke();
    }
    // Reset the timer to 0
    public void ResetCustomTimer()
    {
        _currentTime = 0;
        OnTimerReset?.Invoke();
    }
    // Add a new Time Stamp to _timeStampsList (list of float)
    public void RegisterTimeStamp()
    {
        _timeStampsList.Add(GetTime());
        OnTimeStampRecord?.Invoke();
    }
    public void SetDelayToEvent(float delay)
    {
        _delayToEvent = delay;
    }
    #endregion

    #region Private
    private void Update()
    {

        CountTime();
        CheckDelayEvent();
    }
  
    // Increment delta time each frame while _isPlaying is true
    private void CountTime()
    {
        if (_isPlaying)
        {
            _currentTime += Time.deltaTime;
        }
    }
    // Check if the _delayToEvent time Bound is passed
    private void CheckDelayEvent()
    {
        if(_currentTime >= _delayToEvent)
        {
            OnEndDelay?.Invoke();
        }
    }
    #endregion



}
