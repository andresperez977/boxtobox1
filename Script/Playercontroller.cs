using UnityEngine;

public class Playercontroller : MonoBehaviour
{
   private bool tocandoelsuelo = false;
    private float verticalSpeed = 0;

    private float horizontalSpeed = 0;

    private Animator  animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("tocandoelsuelo", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
