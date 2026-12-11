using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 11f, -7f);
    public float smooth = 6f;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 want = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, want, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}
