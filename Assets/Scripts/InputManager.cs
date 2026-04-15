using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputManager : MonoBehaviour
{
    public event Action OnJump;
    public event Action OnJ;
    void FixedUpdate()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OnJump?.Invoke();
        }
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            OnJ?.Invoke();
        }
    }

}
