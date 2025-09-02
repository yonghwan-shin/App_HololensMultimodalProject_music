using UnityEngine;
#if NETFX_CORE
using Windows.Devices.Bluetooth.Advertisement;
using System.Runtime.InteropServices.WindowsRuntime;
#endif
public class BluetoothLEReceiver : MonoBehaviour
{
    string targetDeviceName = "Daydream controller";
    string serviceUuid = "{0000fe55-0000-1000-8000-00805f9b34fb}";
    string[] characteristicUuids = {
        "{00000001-1000-1000-8000-00805f9b34fb}",      // CUUID 1
           // "{00002a01-0000-1000-8000-00805f9b34fb}",       // CUUID 2
           //"{00002a57-0000-1000-8000-00805f9b34fb}",       // CUUID 3
    };
#if NETFX_CORE
    private BluetoothLEAdvertisementWatcher watcher;
#endif


}
