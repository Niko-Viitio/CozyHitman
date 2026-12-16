using UnityEngine;
using UnityEngine.InputSystem;

public class DealerMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Behaviour[] disabledWhileOpen;

    private bool[] previousStates;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    private void Update()
    {
        if (IsOpen &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open()
    {
        if (IsOpen || panel == null || Time.timeScale == 0f)
        {
            return;
        }

        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        previousStates = new bool[disabledWhileOpen.Length];
        IsOpen = true;

        for (int i = 0; i < disabledWhileOpen.Length; i++)
        {
            Behaviour component = disabledWhileOpen[i];

            if (component == null || component == this)
            {
                continue;
            }

            previousStates[i] = component.enabled;
            component.enabled = false;
        }

        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Close()
    {
        if (!IsOpen)
        {
            return;
        }

        IsOpen = false;

        if (panel != null)
        {
            panel.SetActive(false);
        }

        for (int i = 0; i < disabledWhileOpen.Length; i++)
        {
            Behaviour component = disabledWhileOpen[i];

            if (component != null && component != this)
            {
                component.enabled = previousStates[i];
            }
        }

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void OnDisable()
    {
        Close();
    }
}