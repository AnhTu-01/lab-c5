using UnityEngine;

public class Lab2_2D_Events : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D col)
    {
        Debug.Log("[2D] Collision with: " + col.gameObject.name);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log("[2D] Trigger enter: " + col.gameObject.name);
    }
}
