using Microsoft.MixedReality.Toolkit;
using Microsoft.MixedReality.Toolkit.Input;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace StudyDesign
{

    public class Study
    {
        //public enum PostureType { WALK, STAND, TreadMill }

        public enum CursorType { Head, Eye, Hand, MM }
        public enum SelectionType { Click, Dwell, Score }
        public int TOTAL_REP = 10;
        public int currentRep = 0;
        public int sub_num;
        public CursorType[] Cursors;
        public CursorType currentCursor;
        public SelectionType[] Selections;
        public SelectionType currentSelection;


        public int currentCursorIndex = 0;
        public int currentSelectionIndex = 0;
        public Study(int _total_repetition = 10, bool demo = false, bool eyeTest = false)
        {
            UnControlledSetSubjectNumber();
            currentCursor = CursorType.MM;

            SetCondition();
        }
        public void ToggleCursor()
        {
            if (currentCursor ==CursorType.Head)
            {
                currentCursor = CursorType.MM;
            }
            else
            {
                currentCursor = CursorType.Head;
            }
            SetCondition();
        }
        public void SetCondition()
        {
            Debug.Log("set condition" + currentCursor.ToString());
            switch (currentCursor)
            {
                case CursorType.Head:
                    GameManager.instance.inputMethod.SetHeadPointer();
                    currentSelection = SelectionType.Dwell;
                    break;
                case CursorType.MM:
                    GameManager.instance.inputMethod.SetMMPointer();
                    GameManager.instance.mmcursor.ONMMCursor();
                    currentSelection = SelectionType.Score;
                    break;
            }
            if (currentCursor != CursorType.MM)
            {
                GameManager.instance.mmcursor.OFFMMCursor();
            }
        }
        public void ChangeCondition()
        {
            if (currentCursor == CursorType.Head)
            {
                currentCursor = CursorType.MM;
            }
            else
            {
                currentCursor=CursorType.Head;
            }
            SetCondition();
        }

        public void NextStep()
        {
            Debug.Log("experiment goes to next step");

            //GameObject.Find("TargetContainer").GetComponent<TargetPosition>().RePositionTargets(GameManager.instance.currentWide);
            currentRep++;    // increase repetition count
                             //GameManager.instance.SendTCPMessage(currentPosture.ToString() + " : " + currentRepetition);
            if (currentRep >= TOTAL_REP) // if repetition ends
            {
                currentRep = 0;
                //currentCursorIndex++;   //go to next cursor type

                //if (currentCursorIndex >= cursors.Length)   //if whole cursor types done
                {
                    //currentCursorIndex = 0;
                    currentCursorIndex++;  // go to next posture

                    if (currentCursorIndex >= Cursors.Length) //whole study END
                    {
                        currentSelectionIndex++;
                        if (currentSelectionIndex >= Selections.Length)
                        {
                            GameManager.instance.SceneChange(GameManager.SCENE.END);

                            return;
                        }
                        else
                        {
                            currentCursorIndex = 0;

                        }
                        currentSelection = Selections[currentSelectionIndex];

                    }
                    else  //next posture
                    {
                        GameManager.instance.SceneChange(GameManager.SCENE.BREAK);

                    }
                    currentCursor = Cursors[currentCursorIndex];

                }
                //currentCursor = cursors[currentCursorIndex];

                SetCondition();
            }
            else
            {
                SetCondition();
                return;
            }
        }
        public void UnControlledSetSubjectNumber(int _total_repetition = 10)
        {
            int temp_subNum = 0;
            while (true)
            {
                string path = string.Format("{0}/{1}/", Application.persistentDataPath, temp_subNum);
                if (UnityEngine.Windows.Directory.Exists(path))
                {
                    temp_subNum++;
                }
                else
                {
                    SetSubjectNumber(temp_subNum, _total_repetition);
                    return;
                }
                if (temp_subNum > 1000)
                {
                    return;
                }
            }
        }
        public void SetSubjectNumber(int _sub_num, int _total_repetition = 10)
        {
            sub_num = _sub_num;
            Debug.Log("subject number set to " + sub_num);
            if (sub_num != -1)
            {

            }
        }

    }
  
    [System.Serializable]
    public class EyeCursorData
    {
        public string cursor_type;
        public SerializableVector3 origin;
        public SerializableVector3 direction;
        public string target_name;
        public bool enabled;
        public bool? isEyeCalibrationValid;
        public bool isEyeTrackingDataValid;
        public bool isEyeTrackingEnabled;
        public bool isEyeTrackingEnabledAndValid;
        public SerializableVector3 latestEyeGazeOrigin;
        public SerializableVector3 latestEyeGazeDirection;
        public string eyeTimestamp;

        public SerializableVector3 ray_origin;
        public SerializableVector3 ray_direction;
        public EyeCursorData(IMixedRealityEyeGazeProvider eyeGazeProvider, Ray? eyeRay)
        {
            cursor_type = "EYE";
            origin = eyeGazeProvider.GazeOrigin;
            direction = eyeGazeProvider.GazeDirection;
            target_name = eyeGazeProvider.GazeTarget?.name;
            enabled = eyeGazeProvider.Enabled;
            isEyeCalibrationValid = eyeGazeProvider.IsEyeCalibrationValid;
            isEyeTrackingDataValid = eyeGazeProvider.IsEyeTrackingDataValid;
            isEyeTrackingEnabled = eyeGazeProvider.IsEyeTrackingEnabled;
            isEyeTrackingEnabledAndValid = eyeGazeProvider.IsEyeTrackingEnabledAndValid;
            latestEyeGazeOrigin = eyeGazeProvider.LatestEyeGaze.origin;
            latestEyeGazeDirection = eyeGazeProvider.LatestEyeGaze.direction;
            eyeTimestamp = eyeGazeProvider.Timestamp.ToString();
            ray_origin = eyeRay.Value.origin;
            ray_direction = eyeRay.Value.direction;

        }
    }
    [System.Serializable]
    public class HeadCursorData
    {
        public string cursor_type;
        public SerializableVector3 origin;
        public SerializableVector3 direction;
        public string target_name;
        public SerializableVector3 ray_origin;
        public SerializableVector3 ray_direction;

        public HeadCursorData(IMixedRealityGazeProvider gazeProvider, Ray HeadRay)
        {

            cursor_type = "HEAD";
            origin = gazeProvider.GazeOrigin;
            direction = gazeProvider.GazeDirection;
            target_name = gazeProvider.GazeTarget?.name;
            ray_origin = HeadRay.origin;
            ray_direction = HeadRay.direction;
        }
    }
    [System.Serializable]
    public class HandCursorData
    {
        public string cursor_type;
        public SerializableVector3 origin;
        public SerializableVector3 direction;
        public string target_name;
        public HandCursorData(Ray HandRay)
        {
            cursor_type = "HAND";
            origin = HandRay.origin;
            direction = HandRay.direction;
            RaycastHit hit;
            if (Physics.Raycast(HandRay, out hit))
            {
                target_name = hit.transform.name;
            }
            else
            {
                target_name = "";
            }
        }
    }
    [System.Serializable]
    public class MMCursorData
    {
        public string cursor_type;
        public SerializableVector3 origin;
        public SerializableVector3 direction;
        public string target_name;
        public bool filteron;
        public float maxspeed;
        public float EH_distance;
        public float[] scores;
        public MMCursorData(MultiModalCursor mmcursor)
        {
            cursor_type = "MM";
            origin = mmcursor.transform.position;
            direction = mmcursor.multimodalCursorDirection;
            target_name = mmcursor.selectedTarget;
            filteron = mmcursor.filterOn;
            maxspeed = mmcursor.anglespeed;
            EH_distance = mmcursor.distance_head_eye;
            scores = mmcursor.GetScores();
        }
        public MMCursorData(Vector3 _origin, Vector3 _direction, string _target_name)
        {
            cursor_type = "MM";
            origin = _origin;
            direction = _direction;
            RaycastHit hit;
            target_name = _target_name;
            //if (Physics.Raycast(new Ray(_origin,_direction), out hit))
            //{
            //    target_name = hit.transform.name;
            //}
            //else
            //{
            //    target_name = "";
            //}
        }
    }
    public class FrameData<T>
    {
        public float timestamp { get; set; }
        public SerializableVector3 head_origin;
        public SerializableVector3 head_forward;
        public SerializableVector3 head_rotation;
        //public SerializableVector3 cursor_origin;
        //public SerializableVector3 cursor_forward;
        //public SerializableVector3 cursor_rotation;
        //public Ray eyeRay;
        public SerializableVector3 eyeRayOrigin;
        public SerializableVector3 eyeRayDirection;
        public T cursorData;
        public SerializableVector3 target_position;
        public SerializableVector3 target_plane_position;
        public float cursor_angular_distance;
        public int start_num;
        public int end_num;
        public int step_num;


        public FrameData(float _timestamp, Transform _head, Ray _eyeRay, T _cursorData, Vector3 _target_position, Vector3 _target_plane_position, float _cursor_angular_distance)
        {
            timestamp = _timestamp;
            head_origin = _head.position;
            head_forward = _head.forward;
            head_rotation = _head.rotation.eulerAngles;
            eyeRayOrigin = _eyeRay.origin;
            eyeRayDirection = _eyeRay.direction;
            cursorData = _cursorData;
            target_position = _target_position;
            target_plane_position = _target_plane_position;
            cursor_angular_distance = _cursor_angular_distance;
            

        }
    }

    [System.Serializable]
    public class TrialData<T>
    {
        public string file_name;
        public int sub_num;
        public List<FrameData<T>> data;
        Study experiment;
        public TrialData(Study _experiment)
        {
            experiment = _experiment;

            sub_num = _experiment.sub_num;
            file_name = SetFileName();
            data = new List<FrameData<T>>();
        }
        public string SetFileName()
        {
            //string builtFileName = $"subject{experiment.sub_num}_posture{GameManager.instance.currentPostureType}_cursor{GameManager.instance.currentCursorType.ToString()}_repetition{experiment.currentRepetition}_{GetCurrentDateTime()}";
            string builtFileName = $"subject{sub_num}_cursor{experiment.currentCursor}_Selection{experiment.currentSelection}_repetition{experiment.currentRep}_{GetCurrentDateTime()}";
            return builtFileName;
        }
        public string GetCurrentDateTime()
        {
            DateTime now = DateTime.Now;
            string currentTime = $"{now.Year}{now.Month}{now.Day}{now.Hour}{now.Minute}{now.Second}";
            return currentTime;
        }
        public void Add(FrameData<T> _timeline)
        {
            data.Add(_timeline);
        }
        public void Clear()
        {
            file_name = string.Empty;
            sub_num = -1;
            data.Clear();
        }

        public void SaveDataJson()
        {
            file_name += string.Join("","");
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            string path = string.Format("{0}/{1}/", Application.persistentDataPath, sub_num);
            byte[] byteData = Encoding.UTF8.GetBytes(json);
            if (!UnityEngine.Windows.Directory.Exists(path))
            {
                UnityEngine.Windows.Directory.CreateDirectory(path);
            }
            UnityEngine.Windows.File.WriteAllBytes(path + file_name + ".json", byteData);
            Debug.Log(path + file_name + ".json" + " Saved");
        }
    }


    [System.Serializable]
    public struct SerializableVector3
    {
        /// <summary>
        /// x component
        /// </summary>
        public float x;

        /// <summary>
        /// y component
        /// </summary>
        public float y;

        /// <summary>
        /// z component
        /// </summary>
        public float z;

        [JsonIgnore]
        public Vector3 UnityVector
        {
            get
            {
                return new Vector3(x, y, z);
            }
        }
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="rX"></param>
        /// <param name="rY"></param>
        /// <param name="rZ"></param>
        public SerializableVector3(float rX, float rY, float rZ)
        {
            x = rX;
            y = rY;
            z = rZ;
        }

        /// <summary>
        /// Returns a string representation of the object
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return System.String.Format("[{0}, {1}, {2}]", x, y, z);
        }

        /// <summary>
        /// Automatic conversion from SerializableVector3 to Vector3
        /// </summary>
        /// <param name="rValue"></param>
        /// <returns></returns>
        public static implicit operator Vector3(SerializableVector3 rValue)
        {
            return new Vector3(rValue.x, rValue.y, rValue.z);
        }

        /// <summary>
        /// Automatic conversion from Vector3 to SerializableVector3
        /// </summary>
        /// <param name="rValue"></param>
        /// <returns></returns>
        public static implicit operator SerializableVector3(Vector3 rValue)
        {
            return new SerializableVector3(rValue.x, rValue.y, rValue.z);
        }
    }

}

