using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using StudyDesign;
using Microsoft.MixedReality.Toolkit.Utilities;


public class GameManager : MonoBehaviour
{
    public enum SCENE { PREP, PRACTICE, BEFORE_TRIAL, TRIAL, AFTER_TRIAL, BREAK, END, FINISHED }
    public SCENE current_scene = SCENE.PREP;
    public static GameManager instance;
    public TextMeshPro debugText;
    public TextMeshPro InfoText;
    // Start is called before the first frame update
    public InputMethod.Control inputMethod = new InputMethod.Control();
    public ControlTargets targetControl;
    public bool demo;
    public StudyDesign.Study study;
    public Transform head;
    //public GameObject chevron;
    public GameObject cursorselectButton;
    public GameObject cursorvisual;
    public GameObject VideoCanvas;
    private bool initialConnection = false;
    [SerializeField] private TrialData<HeadCursorData> data_to_save_head;
    [SerializeField] private TrialData<HandCursorData> data_to_save_hand;
    [SerializeField] private TrialData<EyeCursorData> data_to_save_eye;
    [SerializeField] private TrialData<MMCursorData> data_to_save_MM;
    public float prep_progress = 0f;
    public float prep_connected_progress = 0f;
    public float after_progress = 0f;
    public float break_progress = 0f;
    private float end_progress = 0.0f;
    const float TIME_AFTER = 10.0f;
    private const float bound = 15.0f;
    private float TIME_END = 3.0f;
    float TIME_BREAK = 10f;
    public int maxMsg = 10;
    public BLEBehaviour bLE;
    public ControllerDirection controllerDirection;
    private Queue<string> msg = new Queue<string>();
    public Vector3 newCursorDirection;
    public MultiModalCursor mmcursor;

    public bool isRecording = false;
    private FixedSizeQueue<Vector3> eyeCursorQueue;
    //StudyDesign.FittsLaw fittsLaw;
    [SerializeField]
    public bool Tapped;
    public AudioSource audioSource_success;
    public AudioSource audioSource_fail;
    private float defaultDistance = 2.0f;
    private float MINIMUM_VELOCITY = 1.0f;
    private float before_progress = 0f;

    public void ToggleCursor()
    {
        study.ToggleCursor();
    }
    public void makeSound(bool success)
    {
        if (success)
        {
            if (audioSource_success == null)
            {
                Debug.Log("no audio source detected");
            }
            else
            {
                audioSource_success.Play();
            }
        }
        else
        {
            audioSource_fail.Play();
        }
    }
    private void Awake()
    {
        instance = this;

        head = Microsoft.MixedReality.Toolkit.Utilities.CameraCache.Main.transform;
        targetControl = GameObject.Find("TargetPlaneHolder").GetComponent<ControlTargets>();
        bLE = GameObject.Find("BLEManager").GetComponent<BLEBehaviour>();
        controllerDirection = GameObject.Find("RotationReference").GetComponent<ControllerDirection>();
        mmcursor = GameObject.Find("MultiModalCursorManager").GetComponent<MultiModalCursor>();
        current_scene = SCENE.PREP;
        study = new Study();

    }
    private void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }
    private void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }
    private void Start()
    {

    }

    private void Update()
    {
        SceneUpdate();
    }
    public static void CartesianToSpherical(Vector3 cartCoords, out float outRadius, out float outPolar, out float outElevation)
    {
        if (cartCoords.x == 0)
            cartCoords.x = Mathf.Epsilon;
        outRadius = Mathf.Sqrt((cartCoords.x * cartCoords.x)
                        + (cartCoords.y * cartCoords.y)
                        + (cartCoords.z * cartCoords.z));
        outPolar = Mathf.Atan(cartCoords.z / cartCoords.x);
        if (cartCoords.x < 0)
            outPolar += Mathf.PI;
        outElevation = Mathf.Asin(cartCoords.y / outRadius);
    }

    public Vector3 PolarToCartesian(Vector2 polar)
    {

        //an origin vector, representing lat,lon of 0,0. 

        var origin = new Vector3(0, 0, 1);
        //build a quaternion using euler angles for lat,lon
        var rotation = Quaternion.Euler(polar.y, polar.x, 0);
        //transform our reference vector by the rotation. Easy-peasy!
        var point = rotation * origin;

        return point;
    }
    private float calculateEyeVelocity()
    {
        Vector3[] eye_list = eyeCursorQueue.getValue();
        float _velocity = 0f;
        if (eye_list.Length == 1)
        {
            return MINIMUM_VELOCITY;
        }
        for (int i = 0; i < eye_list.Length; i++)
        {
            if (i == eye_list.Length - 1)
            {
                //last eye frame
            }
            else
            {
                _velocity += Mathf.Abs(Vector3.Angle(eye_list[i], eye_list[i + 1])) / Time.deltaTime;
            }
        }
        _velocity /= (eye_list.Length - 1);
        //Debug.Log(Time.realtimeSinceStartup + "-> " + _velocity);
        return _velocity;
    }
    // Update is called once per frame
    void LateUpdate()
    {

        //rotationReferenceGO.transform.rotation = Quaternion.Euler(getLastDirection());
    }
    void HandleLog(string message, string stackTrace, LogType type)
    {
        if (msg.Count > maxMsg)
        {
            msg.Dequeue();
        }
        msg.Enqueue(message);
        debugText.text = FromQueueToString();
    }
    string FromQueueToString()
    {
        return string.Join("\n", msg.ToArray());
    }
    public void resetSaveData()
    {
        switch (study.currentCursor)
        {
            case Study.CursorType.Head:
                data_to_save_head = new TrialData<HeadCursorData>(study);
                break;
            case Study.CursorType.Eye:
                data_to_save_eye = new TrialData<EyeCursorData>(study);
                break;
            case Study.CursorType.Hand:
                data_to_save_hand = new TrialData<HandCursorData>(study);
                break;
            case Study.CursorType.MM:
                data_to_save_MM = new TrialData<MMCursorData>(study);
                break;
        }

    }
    public void saveData()
    {
        switch (study.currentCursor)
        {
            case Study.CursorType.Head:
                data_to_save_head.SaveDataJson();
                break;
            //case Study.CursorType.Eye:
            //    data_to_save_eye.SaveDataJson();
            //    break;
            //case Study.CursorType.Hand:
            //    data_to_save_hand.SaveDataJson();
                break;
            case Study.CursorType.MM:
                data_to_save_MM.SaveDataJson();
                break;
        }
        resetSaveData();
    }
    public void SceneChange(SCENE scene)
    {
        Debug.Log("Change scene into" + scene);
        current_scene = scene;
        switch (scene)
        {

            case SCENE.PREP:
                break;
            case SCENE.BEFORE_TRIAL:
                //study.SetCondition();
                //targetControl.SetCondition(study.currentSelection);
                break;
            case SCENE.TRIAL:
                VideoCanvas.SetActive(true);
                controllerDirection.resetDirection();
                resetSaveData();
                break;
            case SCENE.AFTER_TRIAL:
                //switch (study.currentCursor)
                //{
                //    case Study.CursorType.Head:
                //        data_to_save_head.SaveDataJson();
                //        break;
                //    case Study.CursorType.Eye:
                //        data_to_save_eye.SaveDataJson();
                //        break;
                //    case Study.CursorType.Hand:
                //        data_to_save_hand.SaveDataJson();
                //        break;
                //    case Study.CursorType.MM:
                //        data_to_save_MM.SaveDataJson();
                //        break;
                //}
                after_progress = 0.0f;
                break;
            case SCENE.BREAK:
                break_progress = 0.0f;
                break;
            case SCENE.END:
                break;
            case SCENE.FINISHED:
                break;
        }
    }
    public void SceneUpdate()
    {
        switch (current_scene)
        {
            case SCENE.PREP:
                VideoCanvas.SetActive(false);

                if ( !bLE.ble.isConnected || !bLE.isConnected)
                {
                    //InfoText.text = "Initializing system... ";
                    //if (!bLE.isConnected)
                    //{
                    //    InfoText.text += "\nConnecting controller...";
                    //}
                    //targetControl.ShowDwellTarget(false);
                    prep_connected_progress = 0.0f;
                }
                else
                {
                    prep_connected_progress += Time.deltaTime;
                    InfoText.text = "Thank you for participating this study.\nPlease select the start button to begin\n";
                    //targetControl.ShowDwellTarget(true);
                    if (prep_connected_progress > 3.0f)
                    {
                        SceneChange(SCENE.TRIAL);
                    }
                }
                //targetControl.ShowTargets(false);
                //chevron.SetActive(false);
                prep_progress += Time.deltaTime;
                if (prep_progress >= 2.5f && !initialConnection)
                {
                    bLE.StartScanHandler();
                    initialConnection = true;
                }
                if (prep_progress >= 3.0f)
                {
                    prep_progress = 0f;

                    controllerDirection.resetDirection();
                }
                break;
            case SCENE.BEFORE_TRIAL:
                //show current condition?
                InfoText.text = "current condition is " 
                    //+ study.currentCursor + " : " + study.currentSelection
                    ;
                //targetControl.ShowTargets(false);
                //targetControl.ShowDwellTarget(true);

                before_progress += Time.deltaTime;
                if (before_progress >= 3.0f)
                {
                    before_progress = 0f;
                    controllerDirection.resetDirection();
                }
                break;
            case SCENE.TRIAL:

                    
                if (!bLE.ble.isConnected || !bLE.isConnected)
                {
                    InfoText.text = "Initializing system...press the connect button. ";
                    if (!bLE.isConnected)
                    {
                        //InfoText.text += "\nConnecting controller...";
                    }
                    //targetControl.ShowDwellTarget(false);
                }
                else
                {
                    InfoText.text = "";
                }

                //targetControl.ShowTargets(true);
                //targetControl.ShowDwellTarget(false);

                //study.fittsLaw.current_elapsed_time += Time.deltaTime;
                //save data
                float currentTime = Time.realtimeSinceStartup;


                //Vector3 currentTargetPosition = targetControl.getOneTarget(study.fittsLaw.endNum).position;
                Vector3 currentTargetPosition = VideoCanvas.transform.position;

                Vector3 currentTargetPlanePosition = controllerDirection.transform.forward;

                Ray eyeRay;

                InputRayUtils.TryGetEyeGazeRay(out eyeRay);
                if (isRecording)
                {
                    switch (study.currentCursor)
                    {
                        case Study.CursorType.Head:
                            HeadCursorData currentHeadCursor = new HeadCursorData(CoreServices.InputSystem.GazeProvider, InputRayUtils.GetHeadGazeRay());
                            float head_cursor_angular_distance = Vector3.Angle((currentTargetPosition - currentHeadCursor.origin), (currentHeadCursor.direction));
                            data_to_save_head.Add(new FrameData<HeadCursorData>(currentTime, head, eyeRay, currentHeadCursor,
                                currentTargetPosition, currentTargetPlanePosition, head_cursor_angular_distance));
                            break;
                            //case Study.CursorType.Eye:
                            //    EyeCursorData currentEyeCursor = new EyeCursorData(CoreServices.InputSystem.EyeGazeProvider, eyeRay);
                            //    float eye_angularDistance = Vector3.Angle((currentTargetPosition - currentEyeCursor.origin), (currentEyeCursor.direction));
                            //    data_to_save_eye.Add(new FrameData<EyeCursorData>(currentTime, study.fittsLaw, head, eyeRay, currentEyeCursor,
                            //        currentTargetPosition, currentTargetPlanePosition, eye_angularDistance));
                            //    break;
                            //case Study.CursorType.Hand:
                            //    InputRayUtils.TryGetHandRay(Handedness.Right, out Ray handRay);
                            //    HandCursorData currentHandCursor = new HandCursorData(handRay);
                            //    float hand_angularDistance = Vector3.Angle((currentTargetPosition - currentHandCursor.origin), (currentHandCursor.direction));
                            //    data_to_save_hand.Add(new FrameData<HandCursorData>(currentTime, study.fittsLaw, head, eyeRay, currentHandCursor,
                            //        currentTargetPosition, currentTargetPlanePosition, hand_angularDistance));
                            break;
                        case Study.CursorType.MM:
                            //MMCursorData currentMMcursor = new MMCursorData(mmcursor.transform.position, mmcursor.multimodalCursorDirection, mmcursor.selectedTarget);
                            MMCursorData currentMMcursor = new MMCursorData(mmcursor);
                            float MM_anularDistance = Vector3.Angle((currentTargetPosition - mmcursor.transform.position), mmcursor.multimodalCursorDirection);
                            data_to_save_MM.Add(new FrameData<MMCursorData>(currentTime, head, eyeRay, currentMMcursor, currentTargetPosition, currentTargetPlanePosition, MM_anularDistance));
                            break;
                    }
                }


                //if (study.fittsLaw.check_timeout() && study.fittsLaw.onGoing == false)
                //{
                //    study.fittsLaw.nextStep(success: false);
                //}
                break;
            case SCENE.AFTER_TRIAL:
                //chevron.SetActive(false);
                //after_progress += Time.deltaTime;
                //targetControl.ShowDwellTarget(false);
                //targetControl.ShowTargets(false);
                //if (after_progress >= 3.0f)
                //{
                //    SceneChange(SCENE.BEFORE_TRIAL);
                //}
                break;
            case SCENE.BREAK:
                InfoText.text = "This session was finished. \nPlease take off the headset and take a rest.\n" +
    "Break time remaining :" + (int)System.Math.Round(break_progress) + "/" + TIME_BREAK;


                //targetControl.ShowTargets(false);
                //targetControl.ShowDwellTarget(false);

                break_progress += Time.deltaTime;
                if (break_progress >= TIME_BREAK)
                {
                    SceneChange(SCENE.BEFORE_TRIAL);
                }
                break;

            case SCENE.END:
                //targetControl.ShowDwellTarget(false);
                //targetControl.ShowTargets(false);

                InfoText.text = "Whole study was finished. \nPlease take off the headset.\nThank you for participating the study.";
                end_progress += Time.deltaTime;
                if (end_progress >= TIME_END)
                {
                    SceneChange(SCENE.FINISHED);
                }
                break;
            case SCENE.FINISHED:
                break;
        }
    }


    //public void SetHeadPointer()
    //{
    //    Debug.Log("Set Head Pointer");
    //    CoreServices.InputSystem.EyeGazeProvider.IsEyeTrackingEnabled = false;
    //    PointerUtils.SetGazePointerBehavior(PointerBehavior.AlwaysOn);

    //    //GameManager.instance.SendTCPMessage("SET HEAD POINTER");
    //    //PointerUtils.SetHandPokePointerBehavior(PointerBehavior.AlwaysOff, Microsoft.MixedReality.Toolkit.Utilities.Handedness.Any);
    //    //PointerUtils.SetHandGrabPointerBehavior(PointerBehavior.AlwaysOff, Microsoft.MixedReality.Toolkit.Utilities.Handedness.Any);
    //    PointerUtils.SetHandRayPointerBehavior(PointerBehavior.AlwaysOff, Microsoft.MixedReality.Toolkit.Utilities.Handedness.Any);
    //    //CoreServices.InputSystem.EyeGazeProvider.IsEyeTr
    //    //GameManager.instance.SetCurrentCursor(CursorType.HEAD);
    //}
    public void SetInputMethod(string method)
    {
        if (method.ToLower().Contains("head"))
        {
            inputMethod.SetHeadPointer();
        }
        else if (method.ToLower().Contains("eye"))
        {
            inputMethod.SetEyePointer();
        }
        else if (method.ToLower().Contains("hand"))
        {
            inputMethod.SetHandRayPointer();
        }
    }
}



