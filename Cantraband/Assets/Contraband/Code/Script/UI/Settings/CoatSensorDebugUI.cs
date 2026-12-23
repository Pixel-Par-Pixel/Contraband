using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the average of the light sensors in real time. Clicking the line shows each sensor.
/// </summary>
public class CoatSensorDebugUI : MonoBehaviour
{
    [SerializeField] private Button _lineButton;
    [SerializeField] private TMP_Text _averageText;
    [SerializeField] private TMP_Text _expandIcon;
    [SerializeField] private GameObject _details;
    [SerializeField] private TMP_Text[] _sensorTexts;

    private CoatSensor _coatSensor;

    private void Awake()
    {
        _lineButton.onClick.AddListener(() => SetExpanded(!_details.activeSelf));
        SetExpanded(false);
    }

    private void OnEnable()
    {
        _coatSensor = InputManager.Instance.GetComponent<CoatSensor>();
    }

    private void Update()
    {
        bool isConnected = _coatSensor.IsConnected;
        _averageText.text = isConnected
            ? $"Light average: {_coatSensor.AverageLight} ({(_coatSensor.IsOpened ? "opened" : "closed")})"
            : "Coat not connected";

        for (int i = 0; i < _sensorTexts.Length; i++)
            _sensorTexts[i].text = $"S{i + 1}: {(isConnected ? _coatSensor.LightValues[i].ToString() : "-")}";
    }

    private void SetExpanded(bool isExpanded)
    {
        _details.SetActive(isExpanded);
        _expandIcon.text = isExpanded ? "-" : "+";
    }
}
