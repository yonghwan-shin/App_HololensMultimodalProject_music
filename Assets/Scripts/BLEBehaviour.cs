using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;


public class BLEBehaviour : MonoBehaviour
{
    public float lastTimestamp=0f;
    float t;
    bool terminate = true;
    public bool useController = false;
    public TextMesh TextIsScanning;
    //, TextTargetDeviceConnection, TextTargetDeviceData, TextDiscoveredDevices;
    
    public Button ButtonStartScan;
    private IEnumerator readCoroutine;
    // Change this to match your device.
    string targetDeviceName = "IMUArduino";
    string serviceUuid = "{19b10000-e8f2-537e-4f6c-d104768a1216}";
    string[] characteristicUuids = {
        "{19b10001-e8f2-537e-4f6c-d104768a1216}",      // CUUID 1
           // "{00002a01-0000-1000-8000-00805f9b34fb}",       // CUUID 2
           //"{00002a57-0000-1000-8000-00805f9b34fb}",       // CUUID 3
    };

    //string targetDeviceName = "Daydream controller";
    //string serviceUuid = "{0000fe55-0000-1000-8000-00805f9b34fb}";
    //string[] characteristicUuids = {
    //    "{00000001-1000-1000-8000-00805f9b34fb}",      // CUUID 1
    //       // "{00002a01-0000-1000-8000-00805f9b34fb}",       // CUUID 2
    //       //"{00002a57-0000-1000-8000-00805f9b34fb}",       // CUUID 3
    //};
    byte[] r;
    byte[] last_r;
    public BLE ble;
    BLE.BLEScan scan;
    public bool isScanning = false, isConnected = false;
    public string deviceId = null;
    IDictionary<string, string> discoveredDevices = new Dictionary<string, string>();
    int devicesCount = 0;
    byte[] valuesToWrite;

    // BLE Threads 
    Thread scanningThread, connectionThread, readingThread, writingThread;

    void Start()
    {
        if (useController)
        {
            targetDeviceName = "Daydream controller";
            serviceUuid = "{0000fe55-0000-1000-8000-00805f9b34fb}";
            characteristicUuids = new string[] {
                "{00000001-1000-1000-8000-00805f9b34fb}",    // CUUID 1
                 // "{00002a01-0000-1000-8000-00805f9b34fb}",       // CUUID 2
                 //"{00002a57-0000-1000-8000-00805f9b34fb}",       // CUUID 3
             };
        }
        ble = new BLE();

        //TextTargetDeviceConnection.text = targetDeviceName + " not found.";
        readingThread = new Thread(ReadBleData);
        //StartScanHandler();
        //readCoroutine = ReadBLEData();
        //StartCoroutine(readCoroutine);
    }

    void Update()
    {

        if (isScanning)
        {
            if (discoveredDevices.Count > devicesCount)
            {
                UpdateGuiText("scan");

                devicesCount = discoveredDevices.Count;
                TextIsScanning.color = Color.yellow;
                TextIsScanning.text = "scanning.";
            }
        }
        else
        {
            //if (TextIsScanning.text != "Not scanning.")
            //{
            //    TextIsScanning.color = Color.white;
            //    TextIsScanning.text = "Not scanning.";
            //}
        }

        // The target device was found.
        //if (deviceId != null && deviceId != "-1" && GameManager.instance.current_scene == GameManager.SCENE.PREP) //CHECK
        if (deviceId != null && deviceId != "-1")
        {


            // Target device is connected and GUI knows.
            if (ble.isConnected && isConnected)
            {
                UpdateGuiText("writeData");
                TextIsScanning.color = Color.cyan;
                TextIsScanning.text = "ok.";
            }
            // Target device is connected, but GUI hasn't updated yet.
            else if (ble.isConnected && !isConnected)
            {
                UpdateGuiText("connected");
                isConnected = true;
                TextIsScanning.color = Color.green;
                TextIsScanning.text = "Connected.";
                // Device was found, but not connected yet. 
            }
            else if (!isConnected)
            {
                TextIsScanning.color = Color.red;
                TextIsScanning.text = "Not Connceted";
                //TextTargetDeviceConnection.text = "Found target device:\n" + targetDeviceName;
            }
        }
        else
        {
            TextIsScanning.text = "";
        }
        //TextIsScanning.text += ble.isConnected;
    }
    private void FixedUpdate()
    {
        //if (ble.isConnected)
        //{
        //    //BLE.ReadPackage();

        //    BLE.ReadPackage();
        //}
    }
    public void StartScanHandler()
    {
        CleanUp();
        devicesCount = 0;
        isScanning = true;
        discoveredDevices.Clear();
        deviceId = null;
        scanningThread = new Thread(ScanBleDevices);
        scanningThread.Start();
        //TextIsScanning.color = new Color(244, 180, 26);
        //TextIsScanning.text = "Scanning...";
        //TextIsScanning.text +=
        //    $"Searching for {targetDeviceName} with \nservice {serviceUuid} and \ncharacteristic {characteristicUuids[0]}";
        //TextDiscoveredDevices.text = "";


        //GameManager.instance.controllerDirection.resetDirection(); // CHECK
    }

    void ScanBleDevices()
    {
        BLE.currentScan = new BLE.BLEScan();
        scan = BLE.ScanDevices();

        Debug.Log("BLE.ScanDevices() started.");
        scan.Found = (_deviceId, deviceName) =>
        {
            if (!discoveredDevices.ContainsKey(_deviceId))
            {
                Debug.Log("found device with name: " + deviceName);
                discoveredDevices.Add(_deviceId, deviceName);
            }

            if (deviceId == null && deviceName == targetDeviceName)
            {
                deviceId = _deviceId;
            }
        };

        scan.Finished = () =>
        {
            isScanning = false;
            Debug.Log("scan finished");
            if (deviceId == null)
                deviceId = "-1";
        };
        while (deviceId == null)
            Thread.Sleep(500);
        scan.Cancel();
        scanningThread = null;
        isScanning = false;

        if (deviceId == "-1")
        {
            
            Debug.Log($"Scan is finished. {targetDeviceName} was not found.");
            return;
        }
        Debug.Log($"Found {targetDeviceName} device with id {deviceId}.");
        
        StartConHandler();
    }

    public void StartConHandler()
    {
        connectionThread = new Thread(ConnectBleDevice);
        connectionThread.Start();
    }

    void ConnectBleDevice()
    {
        if (deviceId != null)
        {
            try
            {
                Debug.Log($"Attempting to connect to {targetDeviceName} device with id {deviceId} ...");
                ble.Connect(deviceId,
                    serviceUuid,
                    characteristicUuids);

            }
            catch (Exception e)
            {
                Debug.Log("Could not establish connection to device with ID " + deviceId + "\n" + e);
            }
        }
        if (ble.isConnected)
            Debug.Log("Connected to: " + targetDeviceName);
    }

    void UpdateGuiText(string action)
    {
        //Debug.Log(action);
        
        switch (action)
        {
            case "scan":
                //TextDiscoveredDevices.text = "";
                
                foreach (KeyValuePair<string, string> entry in discoveredDevices)
                {
                    //TextDiscoveredDevices.text += "DeviceID: " + entry.Key + "\nDeviceName: " + entry.Value + "\n\n";
                    Debug.Log("Added device: " + entry.Key);
                }
                break;
            case "connected":
                
                //TextTargetDeviceConnection.text = "Connected to target device:\n" + targetDeviceName;
                break;
            case "writeData":
                if (!readingThread.IsAlive)
                {
                    
                    //Debug.Log("reading Thread is not alive");
                    readingThread = new Thread(ReadBleData);
                    readingThread.IsBackground = true;
                    readingThread.Start();
                }
                if (r != last_r)
                {
                    //TextTargetDeviceData.text = "Remote angle: " + remoteAngle;
                    last_r = r;
                }
                break;
        }
    }

    private void OnDestroy()
    {
        CleanUp();
    }

    private void OnApplicationQuit()
    {
        CleanUp();
    }

    // Prevent threading issues and free BLE stack.
    // Can cause Unity to freeze and lead
    // to errors when omitted.
    private void CleanUp()
    {
        try
        {
            scan.Cancel();
            ble.Close();
            scanningThread.Abort();
            connectionThread.Abort();
            readingThread.Abort();
            writingThread.Abort();
            terminate = false;
            StopCoroutine(readCoroutine);
        }
        catch (NullReferenceException e)
        {
            Debug.Log("Thread or object never initialized.\n" + e);
        }
    }

    public void StartWritingHandler()
    {
        if (deviceId == "-1" || !isConnected || (writingThread?.IsAlive ?? false))
        {
            Debug.Log("Cannot write yet");
            return;
        }

        //byte[] bytes = new byte[] { 0, 1, 2, 3 };
        //Random random = new Random();
        //int start2 = random.Next(0, bytes.Length);
        //valuesToWrite = new byte[] { bytes[start2] };
        //valuesToWrite = new byte["00002902-0000-1000-8000-00805f9b34fb"];
        //TextTargetDeviceData.text = "Writing some new: " + valuesToWrite[0];

        writingThread = new Thread(WriteBleData);
        writingThread.Start();
    }

    private void WriteBleData()
    {
        bool ok = BLE.WritePackage(deviceId,
            serviceUuid,
            characteristicUuids[0],
            FromString("00002902-0000-1000-8000-00805f9b34fb"));

        Debug.Log($"Writing status: {ok}. {BLE.GetError()}");
        writingThread = null;
    }
    public static byte[] FromString(string uuid)
    {
        var guid = new Guid(uuid).ToByteArray();
        Array.Reverse(guid, 6, 2);
        Array.Reverse(guid, 4, 2);
        Array.Reverse(guid, 0, 4);
        return guid;
    }

    private void ReadBleData(object obj)
    {
        //if (useController) { StartWritingHandler(); }
        while (true)
        {
            //Debug.Log(1000 * (t - Time.time));

            bool result = BLE.ReadPackage();
            if (result)
            {
                //Debug.Log("result");

            }
            else
            {
                Debug.Log("readpackage end");
                TextIsScanning.text = "Disconnected";
                StartScanHandler();
                break;
            }
            //t = Time.time;

        }

        //byte[] packageReceived = BLE.ReadBytes();
        //// Convert little Endian.
        //// In this example we're interested about an angle
        //r = packageReceived;
        //Debug.Log("result: " + r.Length);
        //byte[] packageReceived = BLE.ReadBytes();
        //Convert little Endian.
        //In this example we're interested about an angle
        // value on the first field of our package.
        //remoteAngle = packageReceived[0];
        //Debug.Log("Angle: " + remoteAngle);
        //Thread.Sleep(100);
    }
    IEnumerator ReadBLEData()
    {

        while (terminate)
        {
            yield return new WaitForSecondsRealtime(0.016f);
            try
            {
                if (!BLE.ReadPackage())
                {
                    break;
                }
            }
            catch
            {

            }
        }
    }
}
