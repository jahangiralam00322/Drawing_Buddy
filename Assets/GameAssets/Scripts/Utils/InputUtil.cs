using UnityEngine;

public static class InputUtil
{
    public static bool PressedThisFrame()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return Input.GetMouseButtonDown(0);
#else
        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began;
#endif
    }

    public static bool IsHeld()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return Input.GetMouseButton(0);
#else
        if (Input.touchCount == 0) return false;
        TouchPhase phase = Input.GetTouch(0).phase;
        return phase == TouchPhase.Moved || phase == TouchPhase.Stationary;
#endif
    }

    public static bool ReleasedThisFrame()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return Input.GetMouseButtonUp(0);
#else
        return Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended;
#endif
    }

    public static Vector2 Position()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return Input.mousePosition;
#else
        if (Input.touchCount == 0) return Vector2.zero;
        return Input.GetTouch(0).position;
#endif
    }
}