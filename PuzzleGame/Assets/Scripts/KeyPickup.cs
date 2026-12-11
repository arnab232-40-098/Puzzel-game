using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    void Update() { transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World); }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        if (GameManager.I != null) GameManager.I.GotKey();
        gameObject.SetActive(false);
    }

    public void ResetKey() { gameObject.SetActive(true); }
}
