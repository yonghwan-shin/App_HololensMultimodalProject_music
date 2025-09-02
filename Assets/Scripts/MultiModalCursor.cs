using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using InputMethod;
using UnityEngine.Assertions;
using System;
using System.Linq;
using System.Security.Cryptography;
using StudyDesign;
using Newtonsoft.Json;

public class MultiModalCursor : MonoBehaviour //Get Absolute cursor position wrt target plane, augment new cursor position
{
    public GameObject[] ButtonTargets;
    private const float MAX_DISTANCE = 7.0f;
    private const float FAST_COEF = 0.01f;
    private const int MAX_WINDOW = 60;
    private Transform head;
    private Transform controlTargets;
    [SerializeField]
    private GameObject headCursorVisual;
    [SerializeField]
    private GameObject eyeCursorVisual;
    [SerializeField]
    private GameObject multimodalCursorVisual;

    public InputMethod.Control inputMethod = new InputMethod.Control();
    private GameObject hitObject;
    private bool hitting = false;
    public string selectedTarget;
    public bool speedCap = false;

    public int window = 3;

    private Vector3 headOrigin;
    public Vector3 headDirection;
    private Vector3 gazeOrigin;
    private Vector3 gazeDirection;
    private Vector3 targetPlaneDirection;
    private Vector3 prev_targetPlaneDirection;
    [SerializeField]
    public Vector3 multimodalCursorDirection;
    private float defaultDistance = 2.0f;
    public float timer = 0f;

    public float anglespeed = 1000f;
    public float distance_head_eye = 0f;

    // rotation filter params.
    public bool filterOn = true;
    public float filterFrequency = 60.0f;
    public float filterMinCutoff = 5.0f;
    public float filterBeta = 0.0f;
    public float filterDcutoff = 1.0f;
    private OneEuroFilter HeadYfilter;


    private FixedSizedQueue EyeH;
    private FixedSizedQueue EyeV;
    private int saccadeCount = 0;

    float stableSmoothing = 0.05f;
    float MAX_PLANE_VELOCITY = 5.0f;


    public void ToggleHeadCursor()
    {
        if (headCursorVisual.activeSelf)
        { headCursorVisual.SetActive(false); }
        else
        {
            headCursorVisual.SetActive(true);
        }

    }
    public void ToggleSpeedCap()
    {
        speedCap = !speedCap;
    }
    public void ToggleEyeCursor()
    {
        if (eyeCursorVisual.activeSelf)
        { eyeCursorVisual.SetActive(false); }
        else { eyeCursorVisual.SetActive(true); }
    }
    public void ToggleMMCursor()
    {
        if (multimodalCursorVisual.activeSelf)
        { multimodalCursorVisual.SetActive(false); }
        else { multimodalCursorVisual.SetActive(true); }
    }
    public void ONMMCursor()
    {
        multimodalCursorVisual.SetActive(true);
    }
    public void OFFMMCursor()
    {
        multimodalCursorVisual.SetActive(false);
    }
    void Start()
    {
        //ButtonTargets = GameObject.FindGameObjectsWithTag("TargetSphere");
        inputMethod.SetNewCursor();
        head = Microsoft.MixedReality.Toolkit.Utilities.CameraCache.Main.transform;
        controlTargets = GameObject.Find("TargetPlaneHolder").transform;
        HeadYfilter = new OneEuroFilter(_freq: filterFrequency, _mincutoff: 0.5f, _beta: 0.0001f, _dcutoff: 1);
        //ButtonTargets = GameObject.FindGameObjectsWithTag("TargetSphere");
    }

    void Update()
    {
        HeadYfilter.Filter(head.position.y);
        if (GameManager.instance.study.currentCursor == StudyDesign.Study.CursorType.MM)
        {
            headOrigin = head.position;
            headDirection = head.forward;
            gazeOrigin = CoreServices.InputSystem.EyeGazeProvider.GazeOrigin;
            gazeDirection = CoreServices.InputSystem.EyeGazeProvider.GazeDirection;
            targetPlaneDirection = controlTargets.forward;
            CalculateMultimodalCursor();
            //Draw cursor visual & send event to targets
            OnPointing(multimodalCursorVisual, multimodalCursorDirection, true);
            //OnPointing(eyeCursorVisual, gazeDirection,false);
            OnPointing(headCursorVisual, headDirection, false);
        }
        else if (GameManager.instance.study.currentCursor == StudyDesign.Study.CursorType.Head)
        {
            headOrigin = head.position;
            headDirection = head.forward;
            gazeOrigin = CoreServices.InputSystem.EyeGazeProvider.GazeOrigin;
            gazeDirection = CoreServices.InputSystem.EyeGazeProvider.GazeDirection;
            targetPlaneDirection = controlTargets.forward;
            //Draw cursor visual & send event to targets
            OnPointing(multimodalCursorVisual, multimodalCursorDirection, false);
            //OnPointing(eyeCursorVisual, gazeDirection, false);
            OnPointing(headCursorVisual, headDirection, true);
        }
    }
    private void LateUpdate()
    {
        //Calculate multimodal cursor
        prev_targetPlaneDirection = targetPlaneDirection;

    }

    public (float, float) GetSphericalCoordinates(Vector3 direction)
    {
        float r = direction.magnitude; // 반지름
        float elevation = Mathf.Asin(direction.y / r) * Mathf.Rad2Deg; // 극각 (도 단위)
        float azimuth = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // 방위각 (도 단위)
        return (azimuth, elevation);
    }
    public (float, float) getdiff(Vector3 startDirection, Vector3 targetDirection) // check theta / phi
    {
        (float startTheta, float startPhi) = GetSphericalCoordinates(startDirection);

        // 목표 방향의 구면 좌표 계산
        (float targetTheta, float targetPhi) = GetSphericalCoordinates(targetDirection);

        // 각도의 변화량 계산
        float deltaTheta = targetTheta - startTheta;
        float deltaPhi = targetPhi - startPhi;

        //Debug.Log($"Start θ: {startTheta}°, Start φ: {startPhi}°");
        //Debug.Log($"Target θ: {targetTheta}°, Target φ: {targetPhi}°");
        //Debug.Log($"Change in θ: {deltaTheta}°, Change in φ: {deltaPhi}°");
        return (deltaTheta, deltaPhi);
    }

    public Vector3 SphericalToDirection(float azimuth, float elevation)
    {

        float theta = azimuth * Mathf.Deg2Rad;
        float phi = elevation * Mathf.Deg2Rad;

        float x = Mathf.Cos(phi) * Mathf.Sin(theta);
        float y = Mathf.Sin(phi);
        float z = Mathf.Cos(phi) * Mathf.Cos(theta);

        return new Vector3(x, y, z).normalized;
    }


    private void CalculateMultimodalCursor()
    {
        //(float Hdx, float Hdy) = getdiff(targetPlaneDirection, headDirection);
        //(float Edx, float Edy) = getdiff(targetPlaneDirection, gazeDirection);
        //float plane_velocity = Vector3.Angle(prev_targetPlaneDirection, targetPlaneDirection) / Time.deltaTime;
        ////(float Ex, float Ey) = GetSphericalCoordinates(gazeDirection);
        //if (EyeH.getValue().Length > 0)
        //{
        //    float distancequare = (EyeH.weightedMean() - Edx) * (EyeH.weightedMean() - Edx) + (EyeV.weightedMean() - Edy) * (EyeV.weightedMean() - Edy);

        //    if (distancequare > 25f)
        //    {
        //        //wait!
        //        saccadeCount++;
        //        if (saccadeCount > 3)
        //        {
        //            //reset
        //            EyeH = new FixedSizedQueue(5);
        //            EyeV = new FixedSizedQueue(5);
        //            EyeH.Enqueue(Edx);
        //            EyeV.Enqueue(Edy);
        //            saccadeCount = 0;
        //        }
        //    }
        //    else
        //    {
        //        EyeH.Enqueue(Edx);
        //        EyeV.Enqueue(Edy);
        //    }
        //}
        //else
        //{
        //    EyeH.Enqueue(Edx);
        //    EyeV.Enqueue(Edy);
        //}

        distance_head_eye = Vector3.Angle(headDirection, gazeDirection);
        float distance_cursor_head = Vector3.Angle(headDirection, multimodalCursorDirection);
        Quaternion headcursorRotation = Quaternion.FromToRotation(targetPlaneDirection, headDirection);
        Quaternion multimodalcursorRotation = Quaternion.FromToRotation(targetPlaneDirection, multimodalCursorDirection);
        //(float Hx, float Hy) = GetSphericalCoordinates(headDirection);
        //HeadHqueue.Enqueue(Hx);
        //HeadVqueue.Enqueue(Hy);
        //var HHs = HeadHqueue.getValue();
        //var HVs = HeadVqueue.getValue();

        ////float Dx = Edx - Hdx;
        ////float Dy = Edy - Hdy;
        //float Dx = EyeH.weightedMean() - Hdx;
        //float Dy = EyeV.weightedMean() - Hdy;
        //Hqueue.Enqueue(Dx);
        //Vqueue.Enqueue(Dy);
        //var Hs = Hqueue.getValue();
        //var Vs = Vqueue.getValue();

        //float HchangeX = Mathf.Abs(Hs[Hs.Length - 2]) - Mathf.Abs(Hs[Hs.Length - 1]);
        //float HchangeY = Mathf.Abs(Vs[Vs.Length - 2]) - Mathf.Abs(Vs[Vs.Length - 1]);
        //float offsetX = HHs[HHs.Length - 2] - HHs[HHs.Length - 1];
        //float offsetY = HVs[HVs.Length - 2] - HVs[HVs.Length - 1];
        float smoothingfactor = 0.5f;

        Vector3 currentTargetPosition = new Vector3();
        //GameManager.instance.targetControl.getOneTarget(GameManager.instance.study.fittsLaw.endNum).position;
        Vector3 headPosition = head.position;
        Vector3 forward = (currentTargetPosition - headPosition).normalized;
        Vector3 up = Vector3.up;
        Vector3 right = Vector3.Cross(up, forward);
        up = Vector3.Cross(forward, right);
        Quaternion rot = Quaternion.LookRotation(forward, up);


        //Vector3 relativeHead = Quaternion.Inverse(controlTargets.rotation) * headDirection;
        //Vector3 relativeMM = Quaternion.Inverse(controlTargets.rotation) * multimodalCursorDirection;
        Vector3 relativeHead = Quaternion.Inverse(rot) * headDirection;
        Vector3 relativeMM = Quaternion.Inverse(rot) * multimodalCursorDirection;


        if (Vector3.Angle(gazeDirection, multimodalCursorDirection) > distance_head_eye && Vector3.Angle(gazeDirection, multimodalCursorDirection) > 6.0f)
        //if(Vector3.Angle(headDirection, multimodalCursorDirection) > 8.0f)
        {
            filterOn = false;
            timer = 0f;
            smoothingfactor = 0.5f;
            anglespeed = float.MaxValue;
        }
        else
        {
            if (distance_head_eye < MAX_DISTANCE)
            {
                timer += Time.deltaTime;
                if (timer > 0.3f)
                {
                    filterOn = true;
                    if (distance_head_eye < MAX_DISTANCE / 2)
                    {
                        smoothingfactor = 0.05f;
                        anglespeed = 9f;
                    }
                    else
                    {
                        smoothingfactor = 0.03f;
                        anglespeed = 6f;
                    }


                }
                else
                {
                    smoothingfactor = 0.5f;
                    anglespeed = float.MaxValue;
                }

            }
            else
            {
                timer = 0f;
                filterOn = false;
                smoothingfactor = 0.5f;
                anglespeed = float.MaxValue;
            }
        }
        //float adaptiveAlpha = stableSmoothing + (1 - stableSmoothing) * Mathf.Min(plane_velocity / MAX_PLANE_VELOCITY, 1f);
        float adaptiveAlpha = stableSmoothing + (1 - stableSmoothing) * Mathf.Min(smoothingfactor, 1f);
        //multimodalCursorDirection = SphericalToDirection(HHs[HHs.Length - 2] - offsetX, HVs[HVs.Length - 2] - offsetY);

        Quaternion newmultimodalR;
        if (speedCap)
        {
            newmultimodalR = Quaternion.RotateTowards(multimodalcursorRotation, headcursorRotation, anglespeed * Time.deltaTime);
        }
        else
        {
            newmultimodalR = Quaternion.Slerp(multimodalcursorRotation, headcursorRotation, adaptiveAlpha);
        }


        //Debug.Log(adaptiveAlpha);
        Renderer renderer = multimodalCursorVisual.GetComponent<Renderer>();
        if (smoothingfactor <= 0.05f) // slow
        {
            renderer.material.color = Color.blue;
            //multimodalCursorVisual.transform.localScale
        }
        else
        {
            renderer.material.color = Color.white;
        }
        //if (distance_head_eye < MAX_DISTANCE / 2)
        //{

        //    newmultimodalR = SmoothDamp(multimodalcursorRotation, headFiltered, ref deriv, 0.05f);
        //    //newmultimodalR = headFiltered;
        //}
        //else if (distance_head_eye < MAX_DISTANCE)
        //{
        //    newmultimodalR = SmoothDamp(multimodalcursorRotation, headFiltered, ref deriv, 0.08f);

        //}
        //else if (distance_head_eye < MAX_DISTANCE * 2)
        //{
        //    newmultimodalR = SmoothDamp(multimodalcursorRotation, headFiltered, ref deriv, 0.0001f);
        //}
        //else
        //{
        //    newmultimodalR = headcursorRotation;
        //}

        //Quaternion multimodalR = filteredQuat;




        //multimodalCursorDirection = newmultimodalR * targetPlaneDirection;
        //Vector3 smoothedMM = Vector3.RotateTowards(relativeMM, relativeHead, Mathf.Deg2Rad * anglespeed * Time.deltaTime, 1.0f);
        //Debug.Log(smoothedMM);
        Vector3 smoothedMM = Vector3.Slerp(relativeMM, relativeHead, adaptiveAlpha);
        if (smoothingfactor <= 0.05f)
        {
            //smoothedMM = Vector3.RotateTowards(relativeMM, smoothedMM, anglespeed * Mathf.Deg2Rad * Time.deltaTime, 1.0f);
            //smoothedMM.y = Mathf.Lerp(relativeMM.y, smoothedMM.y, 0.1f * Time.deltaTime);
        }

        //multimodalCursorDirection = controlTargets.rotation * smoothedMM;
        multimodalCursorDirection = rot * smoothedMM.normalized;



    }
    public float[] GetScores()
    {
        float[] scores = new float[ButtonTargets.Length];
        for (int i = 0; i < ButtonTargets.Length; i++)
        {
            scores[i] = ButtonTargets[i].GetComponent<TargetBehaviour>().current_score;
        }
        return scores;
    }
    public (float, GameObject) CheckScores()
    {
        float highestValue = float.MinValue;
        GameObject highestGameObject = null;

        foreach (GameObject obj in ButtonTargets)
        {

            float value = obj.GetComponent<TargetBehaviour>().current_score;
            if (highestValue < value)
            {
                highestValue = value;
                highestGameObject = obj;
            }


            //Debug.Log(obj.transform.parent.name);
        }
        return (highestValue, highestGameObject);

    }
    private void OnPointing(GameObject cursortype, Vector3 cursorDirection, bool Active)
    {
        if (!Active)
        {
            cursortype.SetActive(false);
            return;
        }
        else
        {
            cursortype.SetActive(true);
        }
        //GameObject currentTargetObject = new GameObject();
        ////GameManager.instance.targetControl.getOneTarget(GameManager.instance.study.fittsLaw.endNum).gameObject;
        //TargetBehaviour targetBehaviour = currentTargetObject.GetComponent<TargetBehaviour>();


        if (GameManager.instance.study.currentSelection == StudyDesign.Study.SelectionType.Score && (GameManager.instance.current_scene == GameManager.SCENE.TRIAL))
        {
            //Debug.Log(GameManager.instance.study.currentSelection + " " + GameManager.instance.current_scene + GameManager.instance.study.currentCursor);
            (float score, GameObject highestObject) = CheckScores();
            TargetBehaviour cB = highestObject.GetComponent<TargetBehaviour>();

            if (cB.current_target_type == TargetBehaviour.TARGET_TYPE.TARGET && score > 0.5f)
            {
                if (cB.current_dwell_status == TargetBehaviour.DWELL_EVENT_TYPE.OFF) { cB.dwellStartEvent.Invoke(); }
                cB.current_dwell_status = TargetBehaviour.DWELL_EVENT_TYPE.ON;
                foreach (GameObject obj in ButtonTargets)
                {
                    if (obj.Equals(highestObject))
                    {

                    }
                    else
                    {
                        obj.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                    }
                }
            }
            else
            {
                foreach (GameObject obj in ButtonTargets)
                {
                    obj.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                }
                //targetBehaviour.dwellEndEvent.Invoke();
                if (GameManager.instance.current_scene == GameManager.SCENE.BEFORE_TRIAL || GameManager.instance.current_scene == GameManager.SCENE.PREP)
                {

                }
                else
                {
                    //GameManager.instance.targetControl.dwell_target.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                }

            }
        }

        RaycastHit hit;
        float distance = defaultDistance;


        if (Physics.Raycast(transform.position, cursorDirection, out hit)) // if cursor is on the object
        {
            //Debug.Log(GameManager.instance.study.currentSelection + " " + GameManager.instance.current_scene + GameManager.instance.study.currentCursor);
            GameObject go = hit.transform.gameObject;
            distance = hit.distance - 0.02f;
            //if (GameManager.instance.study.currentSelection == StudyDesign.Study.SelectionType.Score && !go.name.StartsWith("Dwell"))
            //{
            //    Debug.Log("No go here");
            //}
            //else
            if (GameManager.instance.study.currentSelection != StudyDesign.Study.SelectionType.Score || GameManager.instance.current_scene == GameManager.SCENE.BEFORE_TRIAL || GameManager.instance.current_scene == GameManager.SCENE.PREP)
            {
                //if (cursortype.Equals(multimodalCursorVisual))
                {
                    //GameObject go = hit.transform.gameObject;
                    if ((go.tag == "TargetSphere"))
                    {
                        TargetBehaviour cB = go.GetComponent<TargetBehaviour>();
                        if ((cB.current_target_type == TargetBehaviour.TARGET_TYPE.TARGET) || (cB.current_target_type == TargetBehaviour.TARGET_TYPE.BUTTON))
                        {
                            if (cB.current_dwell_status == TargetBehaviour.DWELL_EVENT_TYPE.OFF) { cB.dwellStartEvent.Invoke(); }
                            cB.current_dwell_status = TargetBehaviour.DWELL_EVENT_TYPE.ON;
                        }
                    }
                    else
                    {
                        foreach (GameObject obj in ButtonTargets)
                        {
                            obj.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                        }
                        //GameManager.instance.targetControl.dwell_target.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                    }
                }
                //if (cursortype.Equals(multimodalCursorVisual))
                { selectedTarget = hit.transform.name; }
            }
        } // No object hit => Exit last one
        else
        {
            if (GameManager.instance.study.currentSelection != StudyDesign.Study.SelectionType.Score)
            {
                foreach (GameObject obj in ButtonTargets)
                {
                    obj.GetComponent<TargetBehaviour>().dwellEndEvent.Invoke();
                }
            }
        }
        if (cursortype.Equals(multimodalCursorVisual)) { distance -= 0.01f; }
        Vector3 filteredHeadPosition = new Vector3(head.position.x, HeadYfilter.currValue, head.position.z);
        Vector3 cursorPosition = default;
        if (cursortype.Equals(multimodalCursorVisual))
        {
            cursorPosition = filteredHeadPosition + cursorDirection.normalized * distance;
        }
        else
        {
            cursorPosition = transform.position + cursorDirection.normalized * distance;
        }

        //Vector3 cursorPosition = transform.position + cursorDirection.normalized * distance;
        //Debug.Log(cursorPosition.x + " " + cursorPosition.y + " " + cursorPosition.z);
        cursortype.transform.position = cursorPosition;
        cursortype.transform.LookAt(head);

        cursortype.transform.localScale = new Vector3(distance / defaultDistance, distance / defaultDistance) * 3;
    }

    private Quaternion WeightedAverageQuaternions(Quaternion[] quaternions)//, float[] weights
    {
        Assert.IsTrue(quaternions != null && quaternions.Length > 0);
        //Assert.IsTrue(weights != null && weights.Length >= quaternions.Length);
        //float[] weights = new float[quaternions.Length];
        int count = quaternions.Length;
        Vector3 forwardSum = Vector3.zero;
        Vector3 upwardSum = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            float w = 1f / (i + 1);
            forwardSum += w * (quaternions[i] * Vector3.forward);
            upwardSum += w * (quaternions[i] * Vector3.up);
        }
        forwardSum /= (float)count;
        upwardSum /= (float)count;

        return Quaternion.LookRotation(forwardSum, upwardSum);
    }
    public static Quaternion SmoothDamp(Quaternion rot, Quaternion target, ref Quaternion deriv, float time)
    {
        if (Time.deltaTime < Mathf.Epsilon) return rot;
        // account for double-cover
        var Dot = Quaternion.Dot(rot, target);
        var Multi = Dot > 0f ? 1f : -1f;
        target.x *= Multi;
        target.y *= Multi;
        target.z *= Multi;
        target.w *= Multi;
        // smooth damp (nlerp approx)
        var Result = new Vector4(
            Mathf.SmoothDamp(rot.x, target.x, ref deriv.x, time),
            Mathf.SmoothDamp(rot.y, target.y, ref deriv.y, time),
            Mathf.SmoothDamp(rot.z, target.z, ref deriv.z, time),
            Mathf.SmoothDamp(rot.w, target.w, ref deriv.w, time)
        ).normalized;

        // ensure deriv is tangent
        var derivError = Vector4.Project(new Vector4(deriv.x, deriv.y, deriv.z, deriv.w), Result);
        deriv.x -= derivError.x;
        deriv.y -= derivError.y;
        deriv.z -= derivError.z;
        deriv.w -= derivError.w;

        return new Quaternion(Result.x, Result.y, Result.z, Result.w);
    }
    Quaternion CalculateMedianQuaternion(Quaternion[] quaternionArray)
    {
        // Convert the queue to an array for sorting
        //Quaternion[] quaternionArray = quaternionHistory.ToArray();

        // Sort the array based on the magnitude of the difference from identity quaternion
        System.Array.Sort(quaternionArray, (a, b) => (a.eulerAngles - Quaternion.identity.eulerAngles).sqrMagnitude.CompareTo((b.eulerAngles - Quaternion.identity.eulerAngles).sqrMagnitude));

        // Calculate the index of the median element
        int medianIndex = quaternionArray.Length / 2;

        // Return the median quaternion
        return quaternionArray[medianIndex];
    }
    Quaternion CalculateAverageQuaternion(Quaternion[] quaternions)
    {
        Quaternion sum = Quaternion.identity;

        // Calculate the sum of quaternions
        foreach (Quaternion quat in quaternions)
        {
            sum *= quat;
        }

        // Normalize the sum to get the average quaternion
        Quaternion average = sum.normalized;

        return average;
    }
}
