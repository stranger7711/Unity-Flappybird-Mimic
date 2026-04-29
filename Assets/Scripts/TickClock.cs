using UnityEngine;
using System;

public class TickClock : MonoBehaviour
{
    public static event Action OnTick;
    public int currentTick = 0;
    public int tickRate = 60;
    public float timePassed;
    public static TickClock Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.fixedDeltaTime = 1f / tickRate;
    }
    private void FixedUpdate()
    {
        currentTick++;
        OnTick?.Invoke();
    }
}
