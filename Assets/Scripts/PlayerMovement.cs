using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;
    #region References
    [Header("References")]
    [SerializeField] Camera cameraPlayer;
    [SerializeField] AudioSource audioSource;
    [SerializeField] PlayerData playerData;

    #endregion

    #region Player Statistics
    [Header("Player Statistics")]
    [SerializeField] float walkspeed = 6f;
    [SerializeField] float runspeed = 12f;
    [SerializeField] float jumpower = 7f;
    [SerializeField] float gravity = 10f;
    [SerializeField] float lookSpeed = 2f;
    [SerializeField] float lookXLimit = 45f;
    [SerializeField] float defaultHeight = 2f;
    [SerializeField] float crouchheight = 1f;
    [SerializeField] float crouchSpeed = 3f;

    [Header("Player Interaction Settings")]
    [SerializeField] float interactDistance = 3f;
    [SerializeField] LayerMask interactLayer;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;

    public bool canMove = true;

    #endregion

    #region Player Movement

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;
    }
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void Update()
    {

        Interact();
        float curspeedX;
        float curspeedY;
        float movementDirectionY = moveDirection.y;

        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        if (canMove)
        {

            if (isRunning)
            {
                curspeedX = runspeed * Input.GetAxis("Vertical");
                curspeedY = runspeed * Input.GetAxis("Horizontal");

            }
            else
            {
                curspeedX = walkspeed * Input.GetAxis("Vertical");
                curspeedY = walkspeed * Input.GetAxis("Horizontal");

            }

            moveDirection = (forward * curspeedX) + (right * curspeedY);
        }

        else
        {
            curspeedX = 0;
            curspeedY = 0;
        }


        if (Input.GetButton("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpower;
        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.C) && canMove)
        {
            characterController.height = crouchheight;
            walkspeed = crouchSpeed;
            runspeed = crouchSpeed;

        }
        else
        {
            characterController.height = defaultHeight;
            walkspeed = 6f;
            runspeed = 12f;
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
        {
            audioSource.enabled = true;
        } else
        {
            audioSource.enabled = false;
        }


            characterController.Move(moveDirection * Time.deltaTime);

        if (canMove)
        {
            // Rotate camera vertically (look up/down)
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            cameraPlayer.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

            // Rotate player horizontally (turn left/right)
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
      
        }
    }
    #endregion

    #region Raycasting
    void Interact()
    {
        Ray ray = new(cameraPlayer.transform.position, cameraPlayer.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance, interactLayer)) {

            Debug.Log("Looking at: " + hit.collider.name);

            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null) {

                //Display text
                interactable.OnDisplay();

                if (Input.GetKeyDown(KeyCode.E))
                {
                    //Interact
                    interactable.OnInteract();

                }

            }
           
        }

        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red, 1f);
    }
    #endregion
}
