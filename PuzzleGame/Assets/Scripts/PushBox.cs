using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PushBox : MonoBehaviour
{
    Vector3 startPos;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
    }

    public void ResetBox()
    {
        transform.position = startPos;
        rb.position = startPos;
        PhysicsCompat.SetVelocity(rb, Vector3.zero);
        rb.angularVelocity = Vector3.zero;
    }
}
