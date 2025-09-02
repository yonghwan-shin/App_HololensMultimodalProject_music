using UnityEngine;

public class ObjectSizeChecker : MonoBehaviour
{
    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Vector3 size = renderer.bounds.size;
            Debug.Log(this.transform.name+" Object Size: " + size);
        }
        else
        {
            Debug.LogWarning("No Renderer found on this GameObject!");
        }
    }
}
