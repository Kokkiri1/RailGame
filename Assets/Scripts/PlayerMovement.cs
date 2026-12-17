using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputAction moveAction;

    [SerializeField] private float moveSpeed = 10f;

    void Start()
    {
        // Finds the "Move" action inside the "Player" action map
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        // Reads the 2D input vector (WASD, Arrow keys, or Gamepad Stick)
        Vector2 moveValue = moveAction.ReadValue<Vector2>();

        // moveValue.x automatically equals -1f for Left (A) and 1f for Right (D)
        float moveInput = moveValue.x;

        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime, Space.Self);
    }
}

