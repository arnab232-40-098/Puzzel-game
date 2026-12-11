using UnityEngine;

// Red obstacle that slides back and forth along Z. Touching it = Out.
public class MovingObstacle : MonoBehaviour
{
    public float range = 4.5f;
    public float speed = 3.5f;
    public float offset = 0f;
    float baseZ;

    void Start() { baseZ = transform.position.z; }

    void Update()
    {
        float z = Mathf.PingPong(Time.time * speed + offset, range * 2f) - range;
        Vector3 p = transform.position;
        p.z = baseZ + z;
        transform.position = p;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null && GameManager.I != null)
            GameManager.I.PlayerOut();
    }
}
