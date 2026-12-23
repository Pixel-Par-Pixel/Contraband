using NaughtyAttributes;
using UnityEngine;

/// <summary>
/// Opens and closes the vest in InputManager from the average of the light sensors of the coat.
/// </summary>
[RequireComponent(typeof(InputManager))]
public class CoatSensor : MonoBehaviour
{
    [SerializeField, Expandable] private CoatSensorSettings _settings;

    [Header("Live values")]
    [SerializeField, ReadOnly] private bool _isConnected;
    [SerializeField, ReadOnly] private int[] _lightValues;
    [SerializeField, ReadOnly] private int _averageLight;
    [SerializeField, ReadOnly] private bool _isOpened;

    private InputManager _inputManager;
    private CoatSensorLink _link;

    public bool IsConnected => _isConnected;
    public int[] LightValues => _lightValues;
    public int AverageLight => _averageLight;
    public bool IsOpened => _isOpened;

    private void Start()
    {
        _inputManager = GetComponent<InputManager>();

        // Each scene has its own InputManager, and only the first one survives
        if (InputManager.Instance != _inputManager)
            return;

        _link = new CoatSensorLink();
        _link.Start();
    }

    private void OnDestroy()
    {
        _link?.Stop();
    }

    private void Update()
    {
        if (_link == null)
            return;

        UpdateConnection();
        if (!_isConnected)
            return;

        _lightValues = _link.LightValues;
        _averageLight = ComputeAverage(_lightValues);
        bool isOpened = _settings.IsOpened(_averageLight, _isOpened);
        if (isOpened == _isOpened)
            return;

        _isOpened = isOpened;
        _inputManager.RequestVestState(isOpened);
    }

    private static int ComputeAverage(int[] values)
    {
        int sum = 0;
        foreach (int value in values)
            sum += value;

        return sum / values.Length;
    }

    private void UpdateConnection()
    {
        if (_isConnected == _link.IsConnected)
            return;

        _isConnected = _link.IsConnected;
        if (_isConnected)
        {
            _isOpened = _inputManager.IsVestOpened;
            Debug.Log("[CoatSensor] Coat connected on " + _link.PortName);
        }
        else
        {
            Debug.LogWarning("[CoatSensor] Coat disconnected, trying to reconnect...");
        }
    }
}
