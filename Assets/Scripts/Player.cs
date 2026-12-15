using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections; 

public class Player : MonoBehaviour
{
    // transform.eulerAngles = new Vector3(x, y, z); girar o player , 
    // transform.eulerAngles = new Vector3(0, 0, 0);
    //flipX = true; // virar o player
    //transform.eulerAngles = new Vector3(0, 180, 0);
    public static int Coins = 0;
    public int health = 100;
    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Verificação de Chão")]//Queda infinita
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator animator;

    public int extraJumpValue = 1; // Não mexe
    private int extraJumps;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        extraJumps = extraJumpValue;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveInput = 0f;

        if (isGrounded)
        {
            extraJumps = extraJumpValue; 
        }

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput = -1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput = 1f;

            if (kb.spaceKey.wasPressedThisFrame)
            {
                if (isGrounded)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                }
                else if (extraJumps > 0)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    extraJumps--;
                }
            }
        }

        // Dor de cabeça
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        
        SetAnimation(moveInput);
    }

    void FixedUpdate()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("Player_Idle");
            }
            else
            {
                animator.Play("Player_Run");
            }
        }
        else
        {
            if (rb.linearVelocity.y > 0)
            {
                animator.Play("Player_Jump");
            }
            else
            {
                animator.Play("Player_Fall");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
           health -= 25;
           rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); 
           StartCoroutine(BlinkRed());

           if (health <= 0)
           {
               Die();
           }
        }
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red; 
        yield return new WaitForSeconds(0.1f); 
        spriteRenderer.color = Color.white; 
    }

    private void Die()
    {
        Debug.Log("Player morreu!");
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("Projeto21");
    }
}