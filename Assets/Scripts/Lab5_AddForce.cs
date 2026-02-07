using UnityEngine;
using UnityEngine.InputSystem;

public class Lab5_AddForce : MonoBehaviour
{
    public Rigidbody target;
    public float impulse = 8f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || target == null) return;

        if (kb.fKey.wasPressedThisFrame)
            target.AddForce(Vector3.forward * impulse, ForceMode.Impulse);
    }
}
