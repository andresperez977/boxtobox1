using Unity.VisualScripting;
using UnityEngine;

public class Playercontroller : MonoBehaviour
{
   private bool tocandoelsuelo = false;
    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;

    private Animator  animator;

    private Rigidbody2D rb;

     private PlayerAction playerActions;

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
            rb.linearVelocityY = 5;
        }
    }
}
