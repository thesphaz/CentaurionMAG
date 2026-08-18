using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 10, -8);
    public float smooth = 8f;
    public float lookDownAngle = 30f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
        var lookPos = target.position;
        transform.LookAt(lookPos + Vector3.up * (1 - Mathf.Cos(lookDownAngle * Mathf.Deg2Rad)));
    }
}
