using System.Linq;
using Microsoft.Win32;

/// <summary>
/// Liste les ports com de windows
/// </summary>
public static class BluetoothPorts
{
    private const string SERIAL_PORTS_KEY = @"HARDWARE\DEVICEMAP\SERIALCOMM";
    private const string BLUETOOTH_DRIVER = "BthModem";

    public static string[] GetNames()
    {
        using (RegistryKey key = Registry.LocalMachine.OpenSubKey(SERIAL_PORTS_KEY))
        {
            if (key == null)
                return new string[0];

            return key.GetValueNames()
                .Where(device => device.Contains(BLUETOOTH_DRIVER))
                .Select(device => (string)key.GetValue(device))
                .ToArray();
        }
    }
}
