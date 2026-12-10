using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SeagullInputs : MonoBehaviour
{
    [Header("Character Input Values")] public Vector2 move;
    public Vector2 look;
    public bool jump;
    public bool sprint;
    public bool fly;
    public bool thrust;
    public bool inventory;
    public bool interact;
    public float mouseWheel;
    public bool use;
    public bool throwObject;
    public bool shout;

    public AudioClip eatingAudio;

    [Header("Movement Settings")] public bool analogMovement;

    [Header("Mouse Cursor Settings")] public bool cursorLocked = true;
    public bool cursorInputForLook = true;

    [HideInInspector] public PlayerData playerData;

    private void Awake()
    {
        playerData = gameObject.GetComponent<PlayerData>();
    }

#if ENABLE_INPUT_SYSTEM
    public void OnMove(InputValue value)
    {
        MoveInput(value.Get<Vector2>());
    }

    public void OnLook(InputValue value)
    {
        if (cursorInputForLook) LookInput(value.Get<Vector2>());
    }

    public void OnJump(InputValue value)
    {
        JumpInput(value.isPressed);
    }

    public void OnSprint(InputValue value)
    {
        SprintInput(value.isPressed);
    }

    public void OnFly(InputValue value)
    {
        FlyInput(value.isPressed);
    }

    public void OnThrust(InputValue value)
    {
        ThrustInput(value.isPressed);
    }

    public void OnInventory(InputValue value)
    {
        InventoryInput(value.isPressed);
    }

    public void OnInteract(InputValue value)
    {
        InteractInput(value.isPressed);
    }

    public void OnMouseWheel(InputValue value)
    {
        MouseWheelInput(value.Get<float>());
    }

    public void OnUse(InputValue value)
    {
        // Healing and the eating sound happen in InventoryManager, once an item is really eaten.
        UseInput(value.isPressed);
    }

    public void OnThrowObject(InputValue value)
    {
        ThrowObjectInput(value.isPressed);
    }

    public void OnShout(InputValue value)
    {
        ShoutInput(value.isPressed);
    }
#endif


    public void MoveInput(Vector2 newMoveDirection)
    {
        move = newMoveDirection;
    }

    public void LookInput(Vector2 newLookDirection)
    {
        look = newLookDirection;
    }

    public void JumpInput(bool newJumpState)
    {
        jump = newJumpState;
    }

    public void SprintInput(bool newSprintState)
    {
        sprint = newSprintState;
    }

    public void FlyInput(bool newFlyState)
    {
        fly = newFlyState;
    }

    public void ThrustInput(bool newThrustInput)
    {
        thrust = newThrustInput;
    }

    public void InventoryInput(bool newInventoryState)
    {
        inventory = newInventoryState;
    }

    public void InteractInput(bool newInteractState)
    {
        interact = newInteractState;
    }

    public void MouseWheelInput(float newMouseWheel)
    {
        mouseWheel = newMouseWheel;
    }

    public void UseInput(bool newUseState)
    {
        use = newUseState;
    }

    public void ThrowObjectInput(bool newThrowState)
    {
        throwObject = newThrowState;
    }

    public void ShoutInput(bool newShoutState)
    {
        shout = newShoutState;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // While paused (Time.timeScale = 0) a menu is open and needs the free cursor.
        if (hasFocus && Time.timeScale > 0f) SetCursorState(cursorLocked);
    }

    private void SetCursorState(bool newState)
    {
        Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
    }
}