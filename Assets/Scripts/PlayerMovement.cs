using UnityEngine;
using UnityEngine.InputSystem;

// MAIN CHARACTER: the blue cube the player moves with WASD or the arrow keys.
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    // Values set in the Inspector
    [SerializeField] private string playerName = "Blue Cube";
    [SerializeField] private float moveSpeed = 5f;

    // Private state
    private Rigidbody body;
    private Vector3 moveDirection;
    private bool canMove;

    // Properties
    public string PlayerName
    {
        get { return playerName; }
    }

    public bool CanMove
    {
        get { return canMove; }
        set { canMove = value; }
    }

    // Start values are set here (a MonoBehaviour has no constructor)
    private void Start()
    {
        body = GetComponent<Rigidbody>();
        moveDirection = Vector3.zero;
        canMove = true;
        Debug.Log(playerName + " is ready. Move with WASD or the arrow keys.");
    }

    // Read the keyboard every frame
    private void Update()
    {
        moveDirection = Vector3.zero;

        Keyboard keyboard = Keyboard.current;
        if (!canMove || keyboard == null)
        {
            return;
        }

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveDirection.z += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveDirection.z -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveDirection.x += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveDirection.x -= 1f;

        moveDirection = moveDirection.normalized;
    }

    // Move the Rigidbody in the physics step
    private void FixedUpdate()
    {
        Vector3 step = moveDirection * moveSpeed * Time.fixedDeltaTime;
        body.MovePosition(body.position + step);
    }
}
