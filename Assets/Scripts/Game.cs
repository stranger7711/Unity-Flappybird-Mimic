using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Game : MonoBehaviour
{
    Player player;
    private void Awake()
    {
    }
    void Start()
    {
        player = FindFirstObjectByType<Player>();
        player.transform.position = new Vector3(0, 0, 0);

        QualitySettings.vSyncCount = 0;  // Disable VSync to allow targetFrameRate to work
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        //Debug.Log("Current FPS: " + (1.0f / Time.deltaTime));
    }

}






