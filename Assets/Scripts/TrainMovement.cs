using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class TrainMovement : MonoBehaviour
{
    [Header("Track")]
    [SerializeField] private SplineContainer track;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 10f;

    private InputAction moveAction;
    private float distancePercent = 0f;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();

        float moveInput = moveValue.x;

        // Move forward or backward along the spline
        distancePercent += moveInput * moveSpeed * Time.deltaTime
                           / track.CalculateLength();

        // Keep the train on the track
        distancePercent = Mathf.Clamp01(distancePercent);

        // Get position and direction along the spline
        Vector3 position = track.EvaluatePosition(distancePercent);
        Vector3 direction = track.EvaluateTangent(distancePercent);

        // Move train
        transform.position = position;

        // Rotate train to follow the track
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
