using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] float jumpSpeed;
    private Vector3 inputDirection;
    private Vector3 velocity;
    bool isJumping;
    public bool canMove = true;
    
    [Header("Ground")]
    [SerializeField] private Vector3 groundCheckSize;
    [SerializeField] private Vector3 groundCheckOffset;
    [SerializeField] private LayerMask groundMask;
    bool isGrounded;
    
    [Header("Inputs")]
    [SerializeField] InputActionReference movementActionReference;
    [SerializeField] InputActionReference jumpActionReference;
    
    Rigidbody rigidBody;
    Rigidbody RigidBody => rigidBody == null ? rigidBody = GetComponent<Rigidbody>() : rigidBody;
    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        movementActionReference.action.performed += HorizontalMovementInput; //suscribimos el metodo a la accion y cuando se ejecute la segunda llama a el primero
        movementActionReference.action.canceled += HorizontalMovementCancelled;

        jumpActionReference.action.started += JumpInputStarted; 
        jumpActionReference.action.canceled += JumpInputCancelled; 
    }

    void OnDisable()
    {
        movementActionReference.action.performed -= HorizontalMovementInput; 
        movementActionReference.action.canceled -= HorizontalMovementCancelled;
        
        jumpActionReference.action.started -= JumpInputStarted; 
        jumpActionReference.action.canceled -= JumpInputCancelled; 
    }

    void HorizontalMovementInput(InputAction.CallbackContext context) //se activa mientras el input este apretado
    {
        inputDirection = context.ReadValue<Vector2>();
        HorizontalMovement(inputDirection);
    }

    void HorizontalMovement(Vector2 direction)
    {
        if (!canMove)
        {
            velocity.x = 0f;
            velocity.z = 0f;
            return;
        }
        
        Vector3 moveDirection = (transform.right * direction.x + transform.forward * direction.y);
        velocity.x = moveDirection.x * speed; //guarda cuanto debemos movernos segun el input (a,d)
        velocity.z = moveDirection.z * speed; // (w,s)
    }

    void HorizontalMovementCancelled(InputAction.CallbackContext context) //solo se activa cuando el jugador suelta el input
    {
        inputDirection = Vector2.zero;
        HorizontalMovement(Vector2.zero); //hacemos que la velocidad sea 0 para que el player se detenga
    }

    void JumpInputStarted(InputAction.CallbackContext context)
    {
        if (isGrounded && canMove)
        {
            velocity.y = jumpSpeed;
            isJumping = true;
        }
    }

    void JumpInputCancelled(InputAction.CallbackContext context)
    {
        velocity.y = 0;
        if (!isGrounded && rigidBody.linearVelocity.y > 0)
        {
            velocity.y = 0;
            isJumping = true;
        }
    }
    
    void FixedUpdate()
    {
        HorizontalMovement(inputDirection);
        
        Vector3 currentVelocity = rigidBody.linearVelocity; //pedimos la velocidad actual del personaje
        currentVelocity.x = velocity.x; //modificamos su velocidad en x con la variable que teniamos guardada en el HorizontalMovement
        currentVelocity.z = velocity.z;

        if (isJumping)
        {
            isJumping = false;
            currentVelocity.y = velocity.y;
            velocity.y = 0;
        }
        rigidBody.linearVelocity = currentVelocity; //le aplicamos la velocidad al player
        
        Collider detectedCollider = Physics.OverlapBox(rigidBody.position + groundCheckOffset,  groundCheckSize, transform.rotation , groundMask).FirstOrDefault();
        isGrounded = detectedCollider != null;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(RigidBody.position + groundCheckOffset, groundCheckSize);
    }
    
    public void SetCanMove(bool state)
    {
        canMove = state;
        
        if (!canMove)
        {
            inputDirection = Vector2.zero;
            velocity.x = 0f;
            velocity.z = 0f;
            
            Vector3 v = rigidBody.linearVelocity;
            v.x = 0f;
            v.z = 0f;
            rigidBody.linearVelocity = v;
        }
    }
}
