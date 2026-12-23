using System;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

/// <summary>
///lit les sensors de lumiere en passant le bluetooth
/// Protocol (arduino_hc05_led.ino): send '?', receive "545,530,498" (one light value per sensor).
/// </summary>
public sealed class CoatSensorLink
{
    private const int SENSOR_COUNT = 3;
    private const int BAUD_RATE = 9600;
    private const int TIMEOUT_MS = 1000;
    private const int REPLY_TIMEOUT_MS = 300;
    private const int MAX_MISSED_REPLIES = 10;
    private const int RETRY_DELAY_MS = 2000;

    private readonly ManualResetEvent _stop = new ManualResetEvent(false);
    private Thread _thread;

    private volatile bool _isConnected;
    private volatile int[] _lightValues;
    private volatile string _portName;
    private volatile int _portIndex;

    public bool IsConnected => _isConnected;
    /// <summary>From 0 to 1023. Only meaningful while connected.</summary>
    public int[] LightValues => _lightValues;
    public string PortName => _portName;

    public CancellationTokenSource _stopToken;
    
    public void Start()
    {
        _stopToken = new CancellationTokenSource();
        _ = GetPortLoop();
        // Started last, so that the first port is already known
        _thread = new Thread(Run) { IsBackground = true, Name = "Coat sensor" };
        _thread.Start();
    }

    public void Stop()
    {
        _stop.Set();
        _thread.Join(TIMEOUT_MS);
        _stopToken.Cancel();
    }

    private async Awaitable GetPortLoop()
    {
        try
        {
            while (true)
            {
                if (!_isConnected)
                    TryGetPort(out _portName);
                await Awaitable.WaitForSecondsAsync(RETRY_DELAY_MS / 1000f, _stopToken.Token);
            }
        }
        catch (OperationCanceledException oce)
        {
            //Ignored
        }
    }
    
    private bool TryGetPort(out string portName)
    {
        string[] names = BluetoothPorts.GetNames();
        if (_stop.WaitOne(0) || names.Length == 0)
        {
            portName = null;
            return false;
        }

        portName = names[_portIndex % names.Length];
        return true;
    }

    private void Run()
    {
        do
        {
            if(_portName != null)
            {
                ReadFrom(_portName);

                _portIndex++;
                _portName = null;
            }
        } while (!_stop.WaitOne(RETRY_DELAY_MS));
    }

    // Returns when the port does not answer like the coat, or when the signal is lost
    private void ReadFrom(string portName)
    {
        try
        {
            using (SerialPort port = new SerialPort(portName, BAUD_RATE))
            {
                port.ReadTimeout = REPLY_TIMEOUT_MS;
                port.WriteTimeout = TIMEOUT_MS;
                port.Open();

                AskLights(port);
                int missedReplies = 0;
                while (missedReplies < MAX_MISSED_REPLIES && !_stop.WaitOne(0))
                {
                    if (TryReadLights(port, out int[] lights))
                    {
                        missedReplies = 0;
                        _lightValues = lights;
                        _portName = portName;
                        _isConnected = true;
                    }
                    else
                    {
                        missedReplies++;
                    }
                }
            }
        }
        catch (Exception)
        {
            // Coat switched off, port already in use... Run() tries again later
        }
        finally
        {
            _isConnected = false;
        }
    }

    private static void AskLights(SerialPort port)
    {
        port.Write("?");
    }

    private static bool TryReadLights(SerialPort port, out int[] lights)
    {
        lights = new int[SENSOR_COUNT];
        try
        {
            char firstChar = (char)port.ReadByte();
            AskLights(port);

            string[] parts = (firstChar + port.ReadLine()).Trim().Split(',');
            if (parts.Length != SENSOR_COUNT)
                return false;

            for (int i = 0; i < SENSOR_COUNT; i++)
            {
                if (!int.TryParse(parts[i], out lights[i]))
                    return false;
            }
            return true;
        }
        catch (TimeoutException)
        {
            AskLights(port);
            return false;
        }
    }
}
