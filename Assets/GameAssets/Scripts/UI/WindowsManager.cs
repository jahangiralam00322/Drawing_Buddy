using System;
using System.Collections.Generic;
using UnityEngine;

public class WindowsManager : MonoBehaviour
{
    public static WindowsManager instance;
    Dictionary<Type, BaseWindow> allWindows = new Dictionary<Type, BaseWindow>();
    public static WindowsManager Get() => instance;


    void Awake()
    {
        instance = this;
        BaseWindow[] windows = GetComponentsInChildren<BaseWindow>(true);
        foreach (BaseWindow window in windows)
        {
            Type windowType = window.GetType();
            Debug.Log($"Adding window type: {windowType.Name}");
            allWindows.Add(windowType, window);
            window.Hide();
        }

        Debug.Log($"Found {allWindows.Count} windows.");
    }

    private void Start()
    {
        if (GetWindow<LoadingWindow>() != null) GetWindow<LoadingWindow>().Show();
    }

    public T GetWindow<T>() where T : BaseWindow
    {
        Type targetType = typeof(T);
        if (allWindows.TryGetValue(targetType, out BaseWindow window))
        {
            if (window != null)
            {
                Debug.Log($"Window {targetType} found.");
                return (T)window;
            }
            else
            {
                Debug.LogError($"Window {targetType} found in map but is null. Removing entry.");
                allWindows.Remove(targetType);
            }
        }
        Debug.LogError($"Window {targetType} not found.");
        return null;
    }
    private void HideAllWindows()
    {
        foreach (KeyValuePair<Type, BaseWindow> windowEntry in allWindows)
        {
            windowEntry.Value.Hide();
        }
    }
    public void Show<T>(bool hideAll = true) where T : BaseWindow
    {
        if (hideAll)
        {
            HideAllWindows();
        }
        T targetWindow = GetWindow<T>();
        if (targetWindow != null)
        {
            targetWindow.Show();
        }
    }
}
