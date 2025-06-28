using UnityEngine;
using System;

public class Timer : MonoBehaviour
{
    public event Action OnTimerStarted;
    public event Action OnTimerEnded;
    public event Action<float> OnTimerTick; // Pasa el tiempo restante

    [Header("Configuración")]
    [SerializeField] private float duration = 60f;
    [SerializeField] private bool autoStart = true;

    private float _remainingTime;
    private bool _isRunning;

    public float RemainingTime => _remainingTime;
    public float Duration => duration;
    public bool IsRunning => _isRunning;

    void Start()
    {
        if (autoStart)
        {
            StartTimer();
        }
    }

    void Update()
    {
        if (!_isRunning) return;

        _remainingTime -= Time.deltaTime;
        OnTimerTick?.Invoke(_remainingTime);

        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            _isRunning = false;
            OnTimerEnded?.Invoke();
        }
    }

    public void StartTimer()
    {
        _remainingTime = duration;
        _isRunning = true;
        OnTimerStarted?.Invoke();
    }

    public void StopTimer()
    {
        _isRunning = false;
    }

    public void SetDuration(float newDuration)
    {
        duration = newDuration;
    }
}
