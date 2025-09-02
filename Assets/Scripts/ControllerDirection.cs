using Microsoft.MixedReality.Toolkit.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ControllerDirection : MonoBehaviour
{
    float t;
    public bool editorTest;
    public static ControllerDirection instance;
    private Queue<byte[]> queue = new Queue<byte[]>();

    private Vector3 lastDirection = Vector3.forward;
    private Vector2 last2dDirection = Vector2.up;

    public Quaternion orientation = Quaternion.identity;
    private Quaternion controllerPoseInSensorSpace = Quaternion.identity;
    private Quaternion startFromSensorTransformation = Quaternion.identity;
    public float offsetAngle = 0f;
    private Transform head;
    public float[] quats;
    float lastTime;

    private BLEBehaviour bleBehaviour;
    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        head = CameraCache.Main.transform;
        quats = new float[4];
        bleBehaviour = GameObject.Find("BLEManager").GetComponent<BLEBehaviour>();
    }
    void Update()
    {
        //debugText.text = "Remaining Count:" + queue.Count;
        //this.transform.position = head.position;
        if (queue.Count > 0)
        {
            //ParseController(queue.Last(), true);
            if (bleBehaviour.useController)
            {
                ParseController(queue.Last());
                Vector3 oriVector = getLastDirection();

                float sqrMagnitude = oriVector.sqrMagnitude;
                if (sqrMagnitude > 0)
                {
                    float w = Mathf.Sqrt(sqrMagnitude);
                    oriVector /= w;
                    controllerPoseInSensorSpace = Quaternion.AngleAxis(w * Mathf.Rad2Deg, oriVector);
                    orientation = startFromSensorTransformation * controllerPoseInSensorSpace;
                    this.transform.rotation = Quaternion.Euler(0, offsetAngle, 0) * orientation;
                }
            }
            else
            {
                ConvertByteArrayToFloat(queue.Last(), false);
                this.transform.rotation = Quaternion.Euler(0, offsetAngle, 0) * startFromSensorTransformation * new Quaternion(quats[0], quats[1], quats[2], quats[3]);
            }



            //Debug.Log(Time.realtimeSinceStartup - lastTime + ":" + queue.Count);
            lastTime = Time.realtimeSinceStartup;
            queue.Clear();

        }
        else
        {
            if (lastTime < Time.realtimeSinceStartup - 5f)
            {
                //re-scan the device
                //GameManager.instance.bLE.StartScanHandler();
                lastTime = Time.realtimeSinceStartup;
            }
        }
        //if (editorTest)
        //{
        //    Debug.DrawRay(this.transform.position, lastDirection);
        //}
    }
    public void ParseController(byte[] data, bool rotate = false, bool arduino = true)
    {

        int CLICK_BTN = 0x1;
        int HOME_BTN = 0x2;
        int APP_BTN = 0x4;
        int VOL_DOWN_BTN = 0x8;
        int VOL_UP_BTN = 0x10;

        bool isClickDown = (data[18] & CLICK_BTN) > 0;
        bool isHomeDown = (data[18] & HOME_BTN) > 0;
        bool isAppDown = (data[18] & APP_BTN) > 0;
        bool isVolMinusDown = (data[18] & VOL_DOWN_BTN) > 0;
        bool isVolPlusDown = (data[18] & VOL_UP_BTN) > 0;
        //int time = ((data[0] & 0xFF) << 1 | (data[1] & 0x80) >> 7);

        //int seq = (data[1] & 0x7C) >> 2;
        int xOri = (data[1] & 0x03) << 11 | (data[2] & 0xFF) << 3 | (data[3] & 0xE0) >> 5;
        xOri = (xOri << 19) >> 19;

        int yOri = (data[3] & 0x1F) << 8 | (data[4] & 0xFF);
        yOri = (yOri << 19) >> 19;

        int zOri = (data[5] & 0xFF) << 5 | (data[6] & 0xF8) >> 3;
        zOri = (zOri << 19) >> 19;

        //int xAcc = (data[6] & 0x07) << 10 | (data[7] & 0xFF) << 2 | (data[8] & 0xC0) >> 6;
        //xAcc = (xAcc << 19) >> 19;

        //int yAcc = (data[8] & 0x3F) << 7 | (data[9] & 0xFE) >> 1;
        //yAcc = (yAcc << 19) >> 19;

        //int zAcc = (data[9] & 0x01) << 12 | (data[10] & 0xFF) << 4 | (data[11] & 0xF0) >> 4;
        //zAcc = (zAcc << 19) >> 19;

        //int xGyro = ((data[11] & 0x0F) << 9 | (data[12] & 0xFF) << 1 | (data[13] & 0x80) >> 7);
        //xGyro = (xGyro << 19) >> 19;

        //int yGyro = ((data[13] & 0x7F) << 6 | (data[14] & 0xFC) >> 2);
        //yGyro = (yGyro << 19) >> 19;

        //int zGyro = ((data[14] & 0x03) << 11 | (data[15] & 0xFF) << 3 | (data[16] & 0xE0) >> 5);
        //zGyro = (zGyro << 19) >> 19;

        float f = 4095.0f;
        //float f = 360.0f;
        //var x = xOri * (2 * Mathf.PI / f);
        //var y = yOri * (2 * Mathf.PI / f);
        //var z = zOri * (2 * Mathf.PI / f);
        //var x = -360f * xOri / f;
        //var y = -360f * yOri / f;
        //var z = 360f * zOri / f;
        var x = -xOri;
        var y = -yOri;
        var z = zOri;
        Vector3 oriVector = new Vector3(x, y, z);
        oriVector *= (2 * Mathf.PI / f);

        //Debug.Log("parsing data: time; " + time + " seq: " + seq + " Ori-> " + x + "," + y + "," + z);
        //xTouch = ((data[16] & 0x1F) << 3 | (data[17] & 0xE0) >> 5) / 255.0f;
        //yTouch = ((data[17] & 0x1F) << 3 | (data[18] & 0xE0) >> 5) / 255.0f;
        //if (rotate)
        //{
        //Debug.Log(oriVector.ToString());
        setLastDirection(oriVector);
        //    //queue.Enqueue(oriVector);

        //}
    }

    private void setStartFromSensorTransformation() // make direction to head-forward!
    {
        Vector3 angles = this.controllerPoseInSensorSpace.eulerAngles;
        // reset rotation on Y
        this.startFromSensorTransformation.Set(0, Mathf.Sin(-angles.y * Mathf.Deg2Rad / 2f), 0, Mathf.Cos(angles.y * Mathf.Deg2Rad / 2f));
        // could also reset all, easier to work with
        //this.startFromSensorTransformation = Quaternion.Inverse (this.controllerPoseInSensorSpace);
    }
    public void setLastDirection(Vector3 dir)
    {
        lastDirection = dir;
        last2dDirection = new Vector2(dir.x, dir.z).normalized;
    }
    public Vector3 getLastDirection()
    {
        return lastDirection;
    }
    public Vector2 getLast2dDirection()
    {
        return last2dDirection;
        //return new Vector2(this.transform.forward.x, this.transform.forward.z);
    }
    public Vector2 getLast2dForward()
    {
        //return new Vector3(last2dDirection.x,0,last2dDirection.y);
        return new Vector2(this.transform.forward.x, this.transform.forward.z).normalized;
    }
    public void resetDirection()
    {
        //Vector2 controller = getLast2dDirection();
        Vector3 headForward = head.forward;
        Vector2 head2d = new Vector2(headForward.x, headForward.z).normalized;
        float angle = Vector2.SignedAngle(head2d, getLast2dForward());
        offsetAngle += angle;
        //float angle3 = Vector3.SignedAngle(getLastDirection(), headForward, Vector3.up);

        //Debug.Log(controller + " - " + head + "-" + Quaternion.Euler(0, 0, angle) * controller + ":" + angle + ":" + angle3);
        //Vector3 angles = this.controllerPoseInSensorSpace.eulerAngles;
        // reset rotation on Y
        //this.startFromSensorTransformation.Set(0, Mathf.Sin(-angles.y * Mathf.Deg2Rad / 2f), 0, Mathf.Cos(angles.y * Mathf.Deg2Rad / 2f));
    }
    public void ConvertByteArrayToFloat(byte[] bytes, bool debug = false)
    {
        if (bytes.Length % 4 != 0) throw new ArgumentException();
        float[] floats = new float[bytes.Length / 4];
        float t = 0f;
        float x, y, z, w;

        for (int i = 0; i < floats.Length; i++)
        {
            if (i == floats.Length - 1) { t = BitConverter.ToSingle(bytes, i * 4); continue; }
            floats[i] = BitConverter.ToSingle(bytes, i * 4);

        }
        if (debug)
        {
            Debug.Log(t + " : " + String.Join(",", floats));
        }
        x = floats[0];
        y = floats[1];
        z = floats[2];
        w = floats[3];
        quats = new float[4] { -x, -z, y, w };

        //GameManager.instance.ParseController(bytes, true);
        //GameManager.instance.rotatateReference(floats);
        //GameManager.instance.addControllerData(bytes);
        //return floats;
    }
    public void addControllerData(byte[] data)
    {
        queue.Enqueue(data);
        //Debug.Log(t - Time.time);
        //t = Time.time;
    }
    //public void rotatateReference(float[] quats)
    //{
    //    rotationReferenceGO.transform.rotation = new Quaternion(quats[0], quats[1], quats[2], quats[3]);
    //}
}
