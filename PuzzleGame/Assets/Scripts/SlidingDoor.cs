using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    public float openHeight = 3.3f;
    public float moveSpeed = 4f;
    Vector3 closedPos;
    bool open;

    void Awake() { closedPos = transform.position; }

    void Update()
    {
        Vector3 target = open ? closedPos + Vector3.up * openHeight : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    public void Open() { open = true; }
    public void Close() { open = false; }
}
