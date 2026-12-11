using UnityEngine;

// Opens the linked door while/after a PushBox sits on the plate.
public class PressurePlate : MonoBehaviour
{
    public SlidingDoor door;
    int count;
    Renderer rend;
    Color idle = new Color(0.95f, 0.78f, 0.15f);
    Color active = new Color(0.3f, 0.9f, 0.4f);

    void Awake() { rend = GetComponent<Renderer>(); }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PushBox>() == null) return;
        count++;
        if (door != null) door.Open();
        if (rend != null) rend.material.color = active;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PushBox>() == null) return;
        count = Mathf.Max(0, count - 1);
        if (count == 0 && rend != null) rend.material.color = idle;
    }

    public void ResetState()
    {
        count = 0;
        if (rend != null) rend.material.color = idle;
    }
}
