using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sliders for the low and high light thresholds of the coat.
/// </summary>
public class CoatThresholdsUI : MonoBehaviour
{
    [SerializeField] private CoatSensorSettings _settings;

    [Header("Low threshold: opened below")]
    [SerializeField] private Slider _openedSlider;
    [SerializeField] private TMP_Text _openedValueText;

    [Header("High threshold: closed above")]
    [SerializeField] private Slider _closedSlider;
    [SerializeField] private TMP_Text _closedValueText;

    private void OnEnable()
    {
        _openedSlider.SetValueWithoutNotify(_settings.OpenedThreshold);
        _closedSlider.SetValueWithoutNotify(_settings.ClosedThreshold);
        RefreshTexts();

        _openedSlider.onValueChanged.AddListener(OnOpenedChanged);
        _closedSlider.onValueChanged.AddListener(OnClosedChanged);
    }

    private void OnDisable()
    {
        _openedSlider.onValueChanged.RemoveListener(OnOpenedChanged);
        _closedSlider.onValueChanged.RemoveListener(OnClosedChanged);
        PlayerPrefs.Save();
    }

    // The low threshold can't go above the high one: each slider pushes the other
    private void OnOpenedChanged(float opened)
    {
        if (_closedSlider.value < opened)
            _closedSlider.SetValueWithoutNotify(opened);
        ApplyThresholds();
    }

    private void OnClosedChanged(float closed)
    {
        if (_openedSlider.value > closed)
            _openedSlider.SetValueWithoutNotify(closed);
        ApplyThresholds();
    }

    private void ApplyThresholds()
    {
        _settings.SetThresholds((int)_closedSlider.value, (int)_openedSlider.value);
        RefreshTexts();
    }

    private void RefreshTexts()
    {
        _openedValueText.text = _openedSlider.value.ToString();
        _closedValueText.text = _closedSlider.value.ToString();
    }
}
