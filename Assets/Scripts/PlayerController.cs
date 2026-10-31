using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] float jumpSpeed;
    private Vector2 inputDirection;
    private Vector3 velocity;
    bool isJumping;
    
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
        velocity.x = direction.x * speed; //guarda cuanto debemos movernos segun el input (a,d)
        velocity.z = direction.y * speed; // (w,s) (como vector2 solo recibe X e Y, X=izq/derecha, conecto Y="Arriba/abajo" a la profundidad de Z)
    }

    void HorizontalMovementCancelled(InputAction.CallbackContext context) //solo se activa cuando el jugador suelta el input
    {
        HorizontalMovement(Vector2.zero); //hacemos que la velocidad sea 0 para que el player se detenga
    }

    void JumpInputStarted(InputAction.CallbackContext context)
    {
        if (isGrounded)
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
}
