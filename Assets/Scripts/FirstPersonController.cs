using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    public PlayerInputSystem playerInputSys; //reference to the input system

    public float movementSpeed;
    public float walkSpeed = 8f;
    public float sprintSpeed = 10f;

    public float jumpForce = 5f;
    public float fallMultiplier = 3f;
    public float lowJumpMultiplier = 2f;

    public Rigidbody rb;
    public bool isGrounded = true;
    //public Animator childAnimator;
    public Animator parentAnimator;

    public bool isWalking = false;
    public bool isSprinting = false;
    public bool isJumping = false;
    public bool isCrouching = false;

    public float rotationSpeed = 1f;

    public CinemachinePanTilt _cineCam;

    public static bool IsInteracting = false; //bool for cards to check if player is pressing interact
    [SerializeField] private bool _isInteracting = false;

    public AudioSource walkSound;

    void Awake()
    {
        playerInputSys = new PlayerInputSystem(); //initialises the InputSystem
    }

    void OnEnable()
    {
        playerInputSys.Enable();
    }

    void OnDisable()
    {
        playerInputSys.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        parentAnimator = GetComponent<Animator>();
        //childAnimator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        //check if interacting
        /*if (playerInputSys.Player.Interact.WasPressedThisFrame())
        {
            IsInteracting = true;
        }
        else
        {
            IsInteracting = false;
        }

        if(playerInputSys.Player.Drop.WasPressedThisFrame() )
        {
            gameObject.GetComponent<Inventory>().CardHeld.GetComponent<CardPickUp>().DropCard();
            gameObject.GetComponent<Inventory>().CardHeld.GetComponent<CardPickUp>().timeElapsed = 0f;
            gameObject.GetComponent<Inventory>().playerInv = null;
            gameObject.GetComponent<Inventory>().CardHeld = null;
        }*/

        
        if (Input.GetKeyDown(KeyCode.E))
        {
            print("hmm");
            IsInteracting = true;
        }
        else
        {
            IsInteracting = false;
        }
        _isInteracting = IsInteracting;

        //if (Input.GetKeyDown(KeyCode.Q))
        //{
        //    gameObject.GetComponent<Inventory>().CardHeld.GetComponent<CardPickUp>().DropCard();
        //    gameObject.GetComponent<Inventory>().CardHeld.GetComponent<CardPickUp>().timeElapsed = 0f;


        //    gameObject.GetComponent<Inventory>().playerInv = null;
        //    gameObject.GetComponent<Inventory>().CardHeld = null;
        //}
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        

        //sprinting
        if (playerInputSys.Player.Sprint.IsPressed())
        {
            isSprinting = true;
            isWalking = false;
            movementSpeed = sprintSpeed;
        }
        else
        {
            isSprinting = false;
            isWalking = true;
            movementSpeed = walkSpeed;
        }



        Vector2 moveInput = playerInputSys.Player.Move.ReadValue<Vector2>();
        if (moveInput == Vector2.zero)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }

            Vector3 moveInput3D = new Vector3(moveInput.x, 0f, moveInput.y);

        float panAngle = _cineCam.PanAxis.Value;
        Quaternion panRotation = Quaternion.Euler(0f, panAngle, 0f);


        Vector3 moveDir = panRotation * moveInput3D;

        transform.Translate(moveDir * Time.fixedDeltaTime * movementSpeed, Space.World);
        transform.localRotation = panRotation;
        

        //updating sound for walking
        if(moveDir != Vector3.zero)
        {
            isWalking = true;
            //UpdateAnimations();
            if (!walkSound.isPlaying)
            {
                walkSound.Play();
            }
        }
        else
        {
            isWalking = false;
            //UpdateAnimations();
            walkSound.Stop();
        }

        //better falling logic
        if(rb.linearVelocity.y < 0f) //falling
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if(rb.linearVelocity.y > 0f && !playerInputSys.Player.Jump.IsPressed()) //lower jump
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }


        
    }

    //Ground Collision
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            isJumping = false;
            //UpdateAnimations();
        }
    }



    public void OnJump() //input system method for jump
    {
        if(isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = true;
            isGrounded = false;
            //UpdateAnimations();
        }
    }

    public void OnCrouch() //input system method for crouching
    {
        //Debug.Log("crouching");
        if(isGrounded)
        {
            isCrouching = !isCrouching;
            //UpdateAnimations();
        }
    }

    void UpdateAnimations()
    {
        /*childAnimator.SetBool("isWalking", isWalking);
        childAnimator.SetBool("isJumping", isJumping);
        childAnimator.SetBool("isGrounded", isGrounded);
        childAnimator.SetBool("isCrouching", isCrouching);*/
        parentAnimator.SetBool("isWalking", isWalking);
    }

}
