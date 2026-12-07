using UnityEngine;
using UnityEngine.InputSystem;

// WASD movement on the XZ plane, using the project-wide "Player/Move" action.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float baseSpeed = 7f;
    [SerializeField] float turnSpeed = 720f;   // degrees per second
    [SerializeField] float gravity = -20f;

    // Multiplier other systems can change (carried scrap slows the player in Phase 2).
    public float SpeedMultiplier { get; set; } = 1f;

    CharacterController controller;
    InputAction moveAction;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0f, input.y);
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (move.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + gravity * Time.deltaTime;

        Vector3 velocity = move * (baseSpeed * SpeedMultiplier);
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
