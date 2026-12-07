using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody PlayerRb;
    public InputAction jumpAction;
    public float jumpForce = 10;
    private Animator animator;
    public float gravityModifier;
    private bool isOnGround = true;
    public bool gameover;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtsplatter;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        PlayerRb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        Physics.gravity *= gravityModifier;
        jumpAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && isOnGround && !gameover)
        {
            PlayerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            animator.SetTrigger("Jump_trig");
            dirtsplatter.Stop();
            audioSource.PlayOneShot(jumpSound, 0.5f);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtsplatter.Play();
        }
        else if (collision.gameObject.CompareTag("obstacle"))
        {
            gameover = true;
            animator.SetBool("Death_b", true);
            animator.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtsplatter.Stop();
            audioSource.PlayOneShot(crashSound, 0.5f);
        }
    }
}
