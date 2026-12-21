using UnityEngine;

[CreateAssetMenu(fileName = "CoatSensorSettings", menuName = "Scriptable Objects/CoatSensorSettings")]
public class CoatSensorSettings : ScriptableObject
{
    [Tooltip("On considère le manteau fermé au dessus de cette value")]
    [SerializeField, Range(0, 1023)] private int _closedThreshold = 300;
    [Tooltip("On consièdre le manteau ouvert en dessous de cette value ")]
    [SerializeField, Range(0, 1023)] private int _openedThreshold = 400;

    public int ClosedThreshold => _closedThreshold;
    public int OpenedThreshold => _openedThreshold;

    /// <summary>Entry pour les settings ingame mais ptet on fera autrement</summary>
    public void SetThresholds(int closed, int opened)
    {
        _closedThreshold = closed;
        _openedThreshold = opened;
    }

    public bool IsOpened(int light, bool wasOpened)
    {
        if (_closedThreshold <= _openedThreshold)
            return wasOpened ? light > _closedThreshold : light >= _openedThreshold;

        return wasOpened ? light < _closedThreshold : light <= _openedThreshold;
    }
}
