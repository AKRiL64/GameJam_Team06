using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float speed = 4f;
    private CharacterController controller;
    private InputSystem_Actions input;
    private void Awake()
    { controller = GetComponent<CharacterController>();
        input = new InputSystem_Actions();
        input.Player.Enable();
    }
    
    // Update is called once per frame
    void Update()
    {
        if (EnvironmentManager.Instance.gameState != GameState.Gameplay)
            return;
        Vector2 movement = input.Player.Move.ReadValue<Vector2>();
        Vector3 direction = new Vector3(movement.x, 0f, movement.y);
        if (direction.magnitude > 1f)
        { direction = direction.normalized;
        }
        controller.Move(direction*speed*Time.deltaTime);
    }
}
