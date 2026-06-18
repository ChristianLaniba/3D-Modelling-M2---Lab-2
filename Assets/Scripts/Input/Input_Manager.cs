using UnityEngine;

public class Input_Manager : MonoBehaviour
{
    public static Input_Manager Instance;
    
    [Header("Input Blocking")]
    public bool isInputBlocked = false;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public bool GetMouseButtonDown(int button)
    {
        if (isInputBlocked) return false;
        return Input.GetMouseButtonDown(button);
    }
    
    public bool GetMouseButton(int button)
    {
        if (isInputBlocked) return false;
        return Input.GetMouseButton(button);
    }
    
    public bool GetMouseButtonUp(int button)
    {
        if (isInputBlocked) return false;
        return Input.GetMouseButtonUp(button);
    }
    
    public bool GetKeyDown(KeyCode key)
    {
        if (isInputBlocked) return false;
        return Input.GetKeyDown(key);
    }
    
    public bool GetKey(KeyCode key)
    {
        if (isInputBlocked) return false;
        return Input.GetKey(key);
    }
    
    public float GetAxis(string axisName)
    {
        if (isInputBlocked) return 0f;
        return Input.GetAxis(axisName);
    }
    
    public void BlockInput(bool block)
    {
        isInputBlocked = block;
        Debug.Log($"Input blocking set to: {block}");
    }
}