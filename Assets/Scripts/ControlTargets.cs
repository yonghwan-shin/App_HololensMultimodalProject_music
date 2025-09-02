using Microsoft.MixedReality.Toolkit.Utilities;
using System;
using UnityEngine;

public class ControlTargets : MonoBehaviour
{
    private ControllerDirection rotationReference;
    public GameObject FittsTarget;
    public GameObject dwell_target;
    public GameObject targets;
    public GameObject ObstacleParent;


    public GameObject Obstacle_0;
    public GameObject Obstacle_1;
    public GameObject Obstacle_2;
    public GameObject Obstacle_3;

    private int totalTargetNumber = 9;
    //private float targetSize = 0.10474f;
    private float targetSize = 0.108f;
    private float wide = 0.5f;

    public float smoothTime = 0.3f;
    public Vector3 velocity = Vector3.zero;
    private BLEBehaviour bLE;
    public Vector3 currentBodyDirection = Vector3.zero;
    //private OneEuroFilter<Vector2> dirFilter = new OneEuroFilter<Vector2>(_freq: 60, _mincutoff: 4f, _beta: 0.99f);
    // Start is called before the first frame update
    void Awake()
    {

    }
    private void Start()
    {
        bLE = GameObject.Find("BLEManager").GetComponent<BLEBehaviour>();
    }
    // Update is called once per frame
    void Update()
    {
        transform.position = CameraCache.Main.transform.position;
        //transform.position = new Vector3(CameraCache.Main.transform.position.x,0f, CameraCache.Main.transform.position.z);

        if (bLE.useController)
        {
            currentBodyDirection = ControllerDirection.instance.transform.up;
        }
        else
        {
            currentBodyDirection = ControllerDirection.instance.transform.forward;
        }

        transform.forward = Vector3.SmoothDamp(transform.forward, new Vector3(currentBodyDirection.x, 0, currentBodyDirection.z), ref velocity, smoothTime);

    }
    //public void SetObstacles(int targetNum)
    //{
    //    ObstacleParent.transform.SetParent(getOneTarget(targetNum));
    //    ObstacleParent.transform.localPosition = Vector3.zero;

    //}
    //public void SetObstacles()
    //{
    //    ObstacleParent.transform.SetParent(GameManager.instance.head);
    //    ObstacleParent.transform.localPosition = Vector3.zero;
    //}
    //void MakeDwellTarget()
    //{
    //    //rotationReference = GameObject.Find("RotationReference").GetComponent<ControllerDirection>();
    //    dwell_target = Instantiate(FittsTarget, new Vector3(0, -0.5f, 2), Quaternion.identity);
    //    dwell_target.transform.localScale = Vector3.one * targetSize;
    //    dwell_target.transform.SetParent(transform);
    //    dwell_target.name = "DwellTarget";
    //    dwell_target.GetComponent<TargetBehaviour>().MakeButton();
    //}
    //void MakeObstacles()
    //{
    //    ObstacleParent = new GameObject("ObstacleParent");
    //    ObstacleParent.transform.SetParent(transform);
    //    int totalTargetNumber = 4;
    //    float obstaclewide = 0.15f;
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        //Make Target Objects and move to child of the main object.
    //        GameObject copiedTarget = Instantiate(FittsTarget, new Vector3(0, 0, 2), Quaternion.identity);
    //        copiedTarget.transform.SetParent(ObstacleParent.transform);
    //        copiedTarget.name = "Obstacle_" + i;
    //        copiedTarget.transform.localPosition = new Vector3(obstaclewide * Convert.ToSingle(Math.Sin(i * Math.PI / totalTargetNumber * 2)), obstaclewide * Convert.ToSingle(Math.Cos(i * Math.PI / totalTargetNumber * 2)), 0);
    //        copiedTarget.transform.localScale = Vector3.one * targetSize;
    //        copiedTarget.GetComponent<TargetBehaviour>().MakeObstacle();
    //        if (i == 0) { Obstacle_0 = copiedTarget; }
    //        else if (i == 1) { Obstacle_1 = copiedTarget; }
    //        else if (i == 2) { Obstacle_2 = copiedTarget; }
    //        else if (i == 3) { Obstacle_3 = copiedTarget; }

    //    }
    //}
    //public void SetCurrentTarget(int num)
    //{
    //    //Debug.Log("set current target" + num);
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        if (i == num)
    //        {
    //            targets.transform.GetChild(i).GetComponent<TargetBehaviour>().MakeCurrentTarget();
    //            try
    //            {
    //                SetObstacles(i);
    //                //if (GameManager.instance.study.currentSelection == StudyDesign.Study.SelectionType.Score)
    //                //{

    //                //}
    //                //else
    //                //{

    //                //}
    //            }
    //            catch
    //            {

    //            }
    //        }
    //        else
    //        {
    //            targets.transform.GetChild(i).GetComponent<TargetBehaviour>().UnMakeCurrentTarget();
    //        }
    //    }
    //}
    //public void sendTap()
    //{
    //    //for (int i = 0; i < totalTargetNumber; i++)
    //    //{
    //    //    targets.transform.GetChild(i).GetComponent<TargetBehaviour>().CheckTap();
    //    //}
    //    //getOneTarget(GameManager.instance.study.fittsLaw.endNum).GetComponent<TargetBehaviour>().CheckTap();
    //    dwell_target.GetComponent<TargetBehaviour>().CheckTap();
    //}
    //public void ShowTargets(bool show)
    //{
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        targets.transform.GetChild(i).gameObject.SetActive(show);
    //    }
    //    ObstacleParent.SetActive(show);
    //}
    //public void ShowDwellTarget(bool show)
    //{
    //    //if (GameManager.instance.current_scene != GameManager.SCENE.PREP)
    //    {
    //        dwell_target.transform.localPosition = new Vector3(0, 0, 2);
    //    }
    //    dwell_target.GetComponent<TargetBehaviour>().MakeButton();
    //    dwell_target.SetActive(show);
    //}
    //public void SetCondition(StudyDesign.Study.SelectionType selectionType)
    //{
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        targets.transform.GetChild(i).GetComponent<TargetBehaviour>().ResetTarget(_SELECTION_TYPE: selectionType);
    //    }
    //}
    //public void SetSelectionTechnique(StudyDesign.Study.SelectionType type)
    //{
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        targets.transform.GetChild(i).GetComponent<TargetBehaviour>().SetSelectionMethod(type);
    //    }
    //    dwell_target.GetComponent<TargetBehaviour>().SetSelectionMethod(type);
    //}
    //void makeTargets()
    //{
    //    targets = new GameObject("Targets");
    //    targets.transform.parent = transform;
    //    targets.transform.position = transform.position + new Vector3(0, 0, 2);
    //    for (int i = 0; i < totalTargetNumber; i++)
    //    {
    //        //Make Target Objects and move to child of the main object.
    //        GameObject copiedTarget = Instantiate(FittsTarget, new Vector3(0, 0, 0), Quaternion.identity);
    //        copiedTarget.transform.SetParent(targets.transform);
    //        copiedTarget.name = "Target_" + i;
    //        copiedTarget.transform.localPosition = new Vector3(wide * Convert.ToSingle(Math.Sin(i * Math.PI / totalTargetNumber * 2)), wide * Convert.ToSingle(Math.Cos(i * Math.PI / totalTargetNumber * 2)), 0);
    //        copiedTarget.transform.localScale = Vector3.one * targetSize;

    //    }
    //}
    //public Transform getOneTarget(int targetNum)
    //{
    //    return targets.transform.GetChild(targetNum);
    //}
}
