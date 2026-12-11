using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    Rigidbody rb;
    Vector3 dir;

    void Awake() { rb = GetComponent<Rigidbody>(); }

    void Update()
    {
        Vector2 m = InputHelper.GetMove();
        dir = new Vector3(m.x, 0f, m.y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();
    }

    void FixedUpdate()
    {
        Vector3 v = dir * speed;
        v.y = PhysicsCompat.GetVelocity(rb).y; // keep gravity
        PhysicsCompat.SetVelocity(rb, v);
    }

    public bool IsMoving() { return dir.sqrMagnitude > 0.01f; }

    public void Teleport(Vector3 pos)
    {
        transform.position = pos;
        rb.position = pos;
        PhysicsCompat.SetVelocity(rb, Vector3.zero);
        rb.angularVelocity = Vector3.zero;
    }
}
