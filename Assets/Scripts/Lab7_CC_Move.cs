using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Lab7_CC_Move : MonoBehaviour
{
    public float speed = 6f;
    public float gravity = -20f;
    float yVel;
    CharacterController cc;

    void Awake() => cc = GetComponent<CharacterController>();

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float x = 0, z = 0;
        if (kb.aKey.isPressed) x -= 1;
        if (kb.dKey.isPressed) x += 1;
        if (kb.wKey.isPressed) z += 1;
        if (kb.sKey.isPressed) z -= 1;

        Vector3 move = new Vector3(x, 0, z);
        move = Vector3.ClampMagnitude(move, 1f) * speed;

        if (cc.isGrounded && yVel < 0) yVel = -2f;
        yVel += gravity * Time.deltaTime;
        move.y = yVel;

        cc.Move(move * Time.deltaTime);
    }
}
