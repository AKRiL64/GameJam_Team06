using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float speed = 4f;
    private CharacterController controller;
    private InputSystem_Actions input;
    private float lastDirection = 1;
    [SerializeField] private Animator animator;
    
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
        Vector3 direction = new Vector3(-movement.y, 0f, movement.x);
        if (direction.magnitude > 1f)
        { direction = direction.normalized;
        }
        controller.Move(direction*speed*Time.deltaTime);
        if (direction.magnitude > 0)
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }

        if (movement.x > 0.01f)
            lastDirection = -1f;
        else if (movement.x < -0.01f)
            lastDirection = 1f;

        transform.localScale = new Vector3(lastDirection, 1f, 1f);
        
    }
}
