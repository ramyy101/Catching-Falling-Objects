using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class Catcher : MonoBehaviour
{
    Rigidbody body;
    InputAction movement;
    void Awake()
    {
        body = GetComponent<Rigidbody>();
        movement = new InputAction("Move", InputActionType.Value);
        movement.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        movement.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        movement.AddBinding("<Gamepad>/leftStick");
        movement.Enable();
    }

    void OnDestroy() => movement?.Dispose();
    void FixedUpdate()
    {
        if (!GameManager.Instance || !GameManager.Instance.Playing)
            return;
        Vector2 v = movement.ReadValue<Vector2>();
        Vector3 p = body.position + new Vector3(v.x, 0, v.y) * (10f * Time.fixedDeltaTime);
        body.MovePosition(new Vector3(Mathf.Clamp(p.x, -6.8f, 6.8f), .14f, Mathf.Clamp(p.z, -4.8f, 4.8f)));
    }
}
