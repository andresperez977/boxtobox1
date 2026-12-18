using Unity.VisualScripting;
using UnityEngine;

public class Playercontroller : MonoBehaviour
{
   private bool tocandoelsuelo = false;
    private float verticalSpeed = 0;

    private float horizontalSpeed = 10;

    private Animator  animator;

    private Rigidbody2D rb;

     private PlayerAction playerActions;
    [SerializeField]
    private float jumpSpeed = 6;

    private void Awake()
    {
        playerActions =  new PlayerAction();
        rb= GetComponent<Rigidbody2D>();
    }
     private void OnEnable()
    {
        Debug.Log("has sido eliminado");

        playerActions.Enable();
    }
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("tocandoelsuelo", true);
    }

    // Update is called once per frame
    void Update()
    {
        bool jumpPressed=
        playerActions.Player.Jump.IsPressed();
        Debug.Log("pressed =" +  jumpPressed);

        if (jumpPressed)
        {
            rb.linearVelocityY = jumpSpeed;
           
        }
        Vector2 movement =
        playerActions.Player.Move.ReadValue<Vector2>();
        float inputX = movement.x;
        rb.linearVelocity =  new Vector2 (inputX * horizontalSpeed,rb.linearVelocity.y);
        Debug.Log("movement = " + movement);
    }
}
