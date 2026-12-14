using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float jumpForce = 12f;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.15f;
    [SerializeField] LayerMask groundLayer;

    [SerializeField] AudioSource nonpersistentSoundSource;
    [SerializeField] AudioClip gameOverSound, winSound;
    [SerializeField] LevelUI uiScript;
    [SerializeField] SpriteRenderer playerSpriteRenderer;
    bool isPlaying;

    Rigidbody2D rb;

    float keyboardInput, mobileInput, finalInput;
    bool jumpRequested, isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Setup()
    {
        SetPlayerVisibility(true);
        SetPlayerActive(true);
    }

    void Update()
    {
        // Keyboard movement

        keyboardInput = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            keyboardInput = -1f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            keyboardInput = 1f;
        }
        
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }

        // Check whether the player is touching the ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void FixedUpdate()
    {
        // Combine keyboard and mobile input
        if (mobileInput != 0f)
        {
            finalInput = mobileInput;
        }
        else
        {
            finalInput = keyboardInput;
        }

        // Horizontal movement
        rb.linearVelocity = new Vector2(finalInput * moveSpeed, rb.linearVelocity.y);

        // Jump
        if (jumpRequested && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        jumpRequested = false;
    }

    // Mobile button methods
    
    public void MoveLeft()
    {
        mobileInput = -1f;
    }

    public void MoveRight()
    {
        mobileInput = 1f;
    }

    public void StopMoving()
    {
        mobileInput = 0f;
    }

    public void Jump()
    {
        jumpRequested = true;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isPlaying)
            return;

        if (collision.gameObject.CompareTag("Spike"))
        {
            nonpersistentSoundSource.PlayOneShot(gameOverSound);
            uiScript.ToggleDeathPanel();
            SetPlayerActive(false);
            SetPlayerVisibility(false);
        }
        else if (collision.gameObject.CompareTag("Star"))
        {
            nonpersistentSoundSource.PlayOneShot(winSound);
            uiScript.ToggleWinPanel();
            SetPlayerActive(false);
            SetPlayerVisibility(false);
        }
    }

    public void SetPlayerActive(bool isActive)
    {
        isPlaying = isActive;
    }

    public void SetPlayerVisibility(bool isActive)
    {
        playerSpriteRenderer.enabled = isActive;
    }
}
