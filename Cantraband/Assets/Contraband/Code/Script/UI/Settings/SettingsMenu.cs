using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Button _openButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _panel;

    private void Awake()
    {
        _openButton.onClick.AddListener(() => _panel.SetActive(true));
        _closeButton.onClick.AddListener(() => _panel.SetActive(false));
        _panel.SetActive(false);
    }
}
