using UnityEngine;

public class Lab6_3D_Events : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("[3D] Trigger enter: " + other.name);
    }

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("[3D] Collision enter: " + col.collider.name);
    }
}
