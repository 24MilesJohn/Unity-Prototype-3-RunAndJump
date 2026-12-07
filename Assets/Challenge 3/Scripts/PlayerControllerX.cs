using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerControllerX : MonoBehaviour
{
    public bool gameOver;

    public float floatForce;
    public float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    public InputAction floatAction;

    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;

    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;
    public bool isLowEnough = true;
    public bool isHighEnough = true;

    private float mapTop = 15;
    private float mapButtom = 1;

    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity *= gravityModifier;
        playerAudio = GetComponent<AudioSource>();
        playerRb = GetComponent<Rigidbody>();
        floatAction.Enable();

        // Apply a small upward force at the start of the game
        playerRb.AddForce(Vector3.up * 5, ForceMode.Impulse);

    }

    // Update is called once per frame
    void Update()
    {
        isLowEnough = playerRb.position.y < mapTop;
        isHighEnough = playerRb.position.y > mapButtom;
        // While space is pressed and player is low enough, float up
        if (floatAction.triggered && !gameOver && isLowEnough && isHighEnough)
        {
            playerRb.AddForce(Vector3.up * floatForce, ForceMode.Impulse);
        }
    }
    void LateUpdate()
    {
        if (transform.position.y > mapTop)
        {
            // 将气球的位置限制在最高点
            Vector3 vector3 = transform.position;
            vector3.y = mapTop;
            transform.position = vector3;
            // 消除向上的速度，但允许气球下落
            Vector3 velocity = playerRb.linearVelocity;
            if (velocity.y > 0)
            {
                velocity.y = 0;
                playerRb.linearVelocity = velocity;
            }
        }
        if (transform.position.y < mapButtom)
        {
            // 将气球的位置限制在最低点
            Vector3 vector3 = transform.position;
            vector3.y = mapButtom;
            transform.position = vector3;
            // 消除向下的速度，给气球向上的速度
            Vector3 velocity = playerRb.linearVelocity;
            if (velocity.y < 0)
            {
                velocity.y = 5;
                playerRb.linearVelocity = velocity;
            }
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        // if player collides with bomb, explode and set gameOver to true
        if (other.gameObject.CompareTag("Bomb"))
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("Game Over!");
            Destroy(other.gameObject);
        }

        // if player collides with money, fireworks
        else if (other.gameObject.CompareTag("Money"))
        {
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);
        }

    }

}
