using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [SerializeField] bool _defaultVestOpened;

    public Action<string> OnReadCard;
    public Action<bool> OnVestChanged;

    public bool IsVestOpened { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        /*        OnReadCard += GetNFCReader;
                OnVestChanged += GetVestState;*/

        //Set default vest state
        IsVestOpened = _defaultVestOpened;
        SendFirstOnVestChanged();
    }

    private async void SendFirstOnVestChanged()
    {
        await Task.Delay(10);
        OnVestChanged?.Invoke(_defaultVestOpened);
    }

    public void ReceiveNFCReader(string cardId)
    {
        Debug.Log("Input NFC Value is: " + cardId);
        OnReadCard?.Invoke(cardId);
    }

    public void RequestVestState(bool opened)
    {
        Debug.Log("Input Vest State is: " + opened.ToString());

        IsVestOpened = opened;
        OnVestChanged?.Invoke(opened);
    }

    private void Update()
    {
        KeyboardInputJoueur();
    }

    private void KeyboardInputJoueur()
    {
        //if (Input.inputString != "") Debug.Log(Input.inputString);

        if (Joystick.current != null)
        {
            var buttons = Joystick.current.allControls.OfType<ButtonControl>().ToArray();
            if (buttons.Length > 0 && buttons[0].wasPressedThisFrame)
            {
                RequestVestState(false);
            } else if (buttons.Length > 0 && buttons[0].wasReleasedThisFrame)
            {
                RequestVestState(true);
            }

        }
        if (Keyboard.current != null)
        {
            if (Keyboard.current[Key.O].wasPressedThisFrame)
            {
                RequestVestState(false);
            }
            else if (Keyboard.current[Key.O].wasReleasedThisFrame)
            {
                RequestVestState(true);
            }

            if (Keyboard.current[Key.Digit1].wasPressedThisFrame)
            {
                ReceiveNFCReader("Test1");
            }
            if (Keyboard.current[Key.Digit2].wasPressedThisFrame)
            {
                ReceiveNFCReader("Test2");
            }
            if (Keyboard.current[Key.Digit3].wasPressedThisFrame)
            {
                ReceiveNFCReader("Test3");
            }
            if (Keyboard.current[Key.Digit4].wasPressedThisFrame)
            {
                ReceiveNFCReader("Test4");
            }
        }
    }
}
