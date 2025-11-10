using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;
    public float gravity = -20f;
    public GameObject sword;
    public GameObject cleaver;
    public GameObject hammer;
    private CharacterController controller;
    private Animator animator;
    private Animator cameraanim;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
        HandleAttack();

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            sword.SetActive(true);
            cleaver.SetActive(false);
            hammer.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            sword.SetActive(false);
            cleaver.SetActive(true);
            hammer.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            sword.SetActive(false);
            cleaver.SetActive(false);
            hammer.SetActive(true);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            sword.SetActive(false);
            cleaver.SetActive(false);
            hammer.SetActive(false);
        }
    }

    void HandleMovement()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float horizontal = Input.GetAxisRaw("Vertical"); 
        float vertical = Input.GetAxisRaw("Horizontal");     

    
        Vector3 move = new Vector3(horizontal, 0f, vertical);
        move.Normalize();

        bool isWalking = move.magnitude > 0.1f;

        animator.SetBool("isWalking", isWalking);

     
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (isWalking)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }

      
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            animator.SetBool("isJumping", true);
            cameraanim.Play("Camera Zoom");
        }

  
        if (isGrounded)
        {
            animator.SetBool("isJumping", false);
        }
    }

    void HandleAttack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("isAttacking", true);
        }

 
        if (Input.GetMouseButtonUp(0))
        {
            animator.SetBool("isAttacking", false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Weapon"))
        {
            animator.SetBool("pickupWeapon", true);

            Destroy(other.gameObject);

            StartCoroutine(ResetPickupAnimation());
        }

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Idenified Player");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Lost Sight of Player");
        }
    }

    IEnumerator ResetPickupAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        animator.SetBool("pickupWeapon", false);
    }
}