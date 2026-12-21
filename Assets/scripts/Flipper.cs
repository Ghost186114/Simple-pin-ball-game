using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HingeJoint2D))]
public class Flipper : MonoBehaviour
{
    [SerializeField] private InputAction flipAction;
    [SerializeField] private float restSpeed = 1000f;
    [SerializeField] private float flipSpeed = -1000f;
    [SerializeField] private AudioClip flipSound;

    private bool wasPressed;
    private HingeJoint2D hinge;
    private bool isPressed;


    private void Awake()
    {
        hinge = GetComponent<HingeJoint2D>();
    }

    private void OnEnable()
    {
        flipAction.Enable();
    }

    private void OnDisable()
    {
        flipAction.Disable();
    }

    private void Update()
    {
        // Ignore input while the game is paused.
        if (PauseMenu.IsPaused) return;

        // Read input every frame
        isPressed = flipAction.IsPressed();

        if (isPressed && !wasPressed)
        {
            AudioManager.Play(flipSound);
        }
        wasPressed = isPressed;
    }

    private void FixedUpdate()
    {
        // Update the hinge motor speed based on whether the flipper is pressed or not
        JointMotor2D motor = hinge.motor;
        motor.motorSpeed = isPressed ? flipSpeed : restSpeed;
        hinge.motor = motor;
    }
}