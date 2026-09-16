using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public Vector3 positionOffset = new Vector3(0f, 3f, -6f);
    public float followSpeed = 5f;
    public float rotationSpeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null)
            return;

        // Instantly follow position of target.
        transform.position = target.TransformPoint(positionOffset);

        // Instantly match rotation of target.
        transform.rotation = target.rotation;
    }
}
