using UnityEngine;

public class RagdollOff : MonoBehaviour
{
    void Awake()
    {
        // Tắt vật lý của toàn bộ xương
        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }

        // Tắt collider của xương để không cản CharacterController
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (col is CharacterController) continue;
            col.enabled = false;
        }
    }
}