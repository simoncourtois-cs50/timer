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

    
    /// <summary>
    /// return current time (float with 2 decimal)
    /// </summary>
    /// <returns>returns a float rounded to 2 decimal</returns>
    public float GetTimeRounded()
    {
        return (float)Math.Round(_currentTime, 2);
    }
    
    /// <summary>
    /// return current timer (float not rounded)
    /// </summary>
    /// <returns>returns a float (whole not rounded)</returns>
    public float GetTime()
    {
        return (float)Math.Round(_currentTime, 2);
    }
    
    /// <summary>
    /// return List of time Stamps recorded (List of float with 2 decimal)
    /// </summary>
    /// <returns>return a list of float (rounded with 2 decimal)</returns>
    public List<float> GetTimeStampsList()
    {
        return _timeStampsList;
    }
    #endregion

    #region Void public Method

    
    /// <summary>
    /// Start the timer or restart after pause
    /// </summary>
    /// <returns></returns>
    public void PlayMode()
    {
        _isPlaying = true;
        OnTimerStart?.Invoke();
    }
    /// <summary>
    /// Pause the timer
    /// </summary>
    public void PauseGame()
    {
        _isPlaying = false;
        OnTimerPause?.Invoke();
    }
    /// <summary>
    /// Reset the timer to 0
    /// </summary>
    public void ResetCustomTimer()
    {
        _currentTime = 0;
        OnTimerReset?.Invoke();
    }
    /// <summary>
    /// Add a new Time Stamp to _timeStampsList (list of float)
    /// </summary>
    public void RegisterTimeStamp()
    {
        _timeStampsList.Add(GetTime());
        OnTimeStampRecord?.Invoke();
    }
    /// <summary>
    /// Set a time limit/delay, at the end of the delay, the OnEndDelay Event will be triggered
    /// </summary>
    /// <param name="delay">(float) Time Limit/delay</param>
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
