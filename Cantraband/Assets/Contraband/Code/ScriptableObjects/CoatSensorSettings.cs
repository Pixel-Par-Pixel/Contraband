using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "CoatSensorSettings", menuName = "Scriptable Objects/CoatSensorSettings")]
public class CoatSensorSettings : ScriptableObject
{
    private const string CLOSED_THRESHOLD_KEY = "CoatClosedThreshold";
    private const string OPENED_THRESHOLD_KEY = "CoatOpenedThreshold";

    [Tooltip("On considère le manteau fermé au dessus de cette value")]
    [SerializeField, Range(0, 1023)] private int _closedThreshold = 300;
    [Tooltip("On consièdre le manteau ouvert en dessous de cette value ")]
    [SerializeField, Range(0, 1023)] private int _openedThreshold = 400;

    //pour save
    public int ClosedThreshold => PlayerPrefs.GetInt(CLOSED_THRESHOLD_KEY, _closedThreshold);
    public int OpenedThreshold => PlayerPrefs.GetInt(OPENED_THRESHOLD_KEY, _openedThreshold);

    /// <summary>Called by the settings menu (CoatThresholdsUI)</summary>
    public void SetThresholds(int closed, int opened)
    {
        PlayerPrefs.SetInt(CLOSED_THRESHOLD_KEY, closed);
        PlayerPrefs.SetInt(OPENED_THRESHOLD_KEY, opened);
    }

    [Button("Clear Settings")]
    private void ResetToDefaults()
    {
        PlayerPrefs.DeleteKey(CLOSED_THRESHOLD_KEY);
        PlayerPrefs.DeleteKey(OPENED_THRESHOLD_KEY);
    }

    public bool IsOpened(int light, bool wasOpened)
    {
        int closed = ClosedThreshold;
        int opened = OpenedThreshold;
        if (closed <= opened)
            return wasOpened ? light > closed : light >= opened;

        return wasOpened ? light < closed : light <= opened;
    }
}
