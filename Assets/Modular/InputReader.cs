using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(menuName = "Pac-Man AI/Input Reader")]
public sealed class InputReader : ScriptableObject
{
    public event Action<Vector2> Move;
    public event Action Submit;
    public event Action Pause;

    private InputActionMap actions;
    private InputAction moveAction;
    private InputAction submitAction;
    private InputAction pauseAction;

    public void Initialize()
    {
        if (actions != null)
        {
            actions.Disable();
            actions.Dispose();
            actions = null;
        }

        actions = new InputActionMap("Game");
        moveAction = actions.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");
        moveAction.AddBinding("<Gamepad>/dpad");

        submitAction = actions.AddAction("Submit", InputActionType.Button);
        submitAction.AddBinding("<Keyboard>/enter");
        submitAction.AddBinding("<Keyboard>/space");
        submitAction.AddBinding("<Gamepad>/buttonSouth");

        pauseAction = actions.AddAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");

        moveAction.performed += context => Move?.Invoke(context.ReadValue<Vector2>());
        submitAction.performed += _ => Submit?.Invoke();
        pauseAction.performed += _ => Pause?.Invoke();
        actions.Enable();
    }

    public Vector2 ReadMove()
    {
        if (moveAction == null)
            return Vector2.zero;
        if (!moveAction.enabled)
            actions.Enable();
        return moveAction.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        actions?.Disable();
    }
}
