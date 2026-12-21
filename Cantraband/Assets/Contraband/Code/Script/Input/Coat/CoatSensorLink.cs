using System;
using System.IO.Ports;
using System.Threading;

/// <summary>
///lit les sensors de lumiere en passant le bluetooth
/// Protocol (arduino_hc05_led.ino): send '?', receive "ON,545" (LED state, light value).
/// </summary>
public sealed class CoatSensorLink
{
    private const int BAUD_RATE = 9600;
    private const int TIMEOUT_MS = 1000;
    private const int MAX_MISSED_REPLIES = 3;
    private const int POLL_DELAY_MS = 20;
    private const int RETRY_DELAY_MS = 2000;

    private readonly ManualResetEvent _stop = new ManualResetEvent(false);
    private Thread _thread;

    private volatile bool _isConnected;
    private volatile int _lightValue;
    private volatile string _portName;

    public bool IsConnected => _isConnected;
    /// <summary>From 0 to 1023. Only meaningful while connected.</summary>
    public int LightValue => _lightValue;
    public string PortName => _portName;

    public void Start()
    {
        _thread = new Thread(Run) { IsBackground = true, Name = "Coat sensor" };
        _thread.Start();
    }

    public void Stop()
    {
        _stop.Set();
        _thread.Join(TIMEOUT_MS);
    }

    private void Run()
    {
        do
        {
            foreach (string portName in BluetoothPorts.GetNames())
            {
                if (_stop.WaitOne(0))
                    return;
                ReadFrom(portName);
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
                port.ReadTimeout = TIMEOUT_MS;
                port.WriteTimeout = TIMEOUT_MS;
                port.Open();

                int missedReplies = 0;
                while (missedReplies < MAX_MISSED_REPLIES && !_stop.WaitOne(POLL_DELAY_MS))
                {
                    if (TryReadLight(port, out int light))
                    {
                        missedReplies = 0;
                        _lightValue = light;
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

    private static bool TryReadLight(SerialPort port, out int light)
    {
        light = 0;
        try
        {
            port.Write("?");
            string[] parts = port.ReadLine().Trim().Split(',');
            return parts.Length == 2 && int.TryParse(parts[1], out light);
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
}
