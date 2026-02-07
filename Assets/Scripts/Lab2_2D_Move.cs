using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Lab2_2D_Move : MonoBehaviour
{
    public float speed = 6f;
    private Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void FixedUpdate()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float x = 0;
        if (kb.aKey.isPressed) x -= 1;
        if (kb.dKey.isPressed) x += 1;

        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);
    }
}
