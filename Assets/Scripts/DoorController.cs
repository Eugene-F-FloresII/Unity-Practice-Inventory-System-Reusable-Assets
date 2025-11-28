using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;


enum DoorType
{
    Locked,
    Unlocked,
}

enum DoorState
{
    Open,
    Close
}


public class DoorController : MonoBehaviour, IInteractable
{
    public static DoorController Instance;

    [Header("References")]
    [SerializeField] TextMeshProUGUI displayText;
    [SerializeField] TextMeshProUGUI pState;
    [SerializeField] GameObject DText;

    [Header("Door State")]
    [SerializeField] DoorType myDoor = DoorType.Locked;
    DoorState doorState = DoorState.Close;
    

    private Outline outlineComp;
    private Animator animator;

    #region Open and Close Methods with Animation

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

        animator = GetComponent<Animator>();
        DText.SetActive(false);
  


        doorState = DoorState.Close;
        outlineComp = GetComponent<Outline>();

        animator.Play("Closed");
    }

    
   
    private void Update()
    {
        outlineComp.enabled = false;
        DText.SetActive(false);
        
    }

    public void Open()
    {
        animator.CrossFade("DoorOpen", 0.1f);
        GameAudio.Instance.PlayAudio(1);

    }

    public void Close()
    {
        //Play Animation
        animator.CrossFade("DoorClose", 0.1f);
        GameAudio.Instance.PlayAudio(2);

    }

    public void OnDoorOpenCompleted()
    {
        doorState = DoorState.Open;
    }

    public void OnDoorCloseCompleted()
    {
        doorState = DoorState.Close;
    }

    public void Unlocked()
    {
        myDoor = DoorType.Unlocked;
    }

    #endregion

    #region IInteractable
    public void OnInteract()
    {
        if (myDoor == DoorType.Locked)
        {
            GameAudio.Instance.PlayAudio(3);
            Debug.Log("Door is locked");
            return;
        }

        if (myDoor == DoorType.Unlocked) {
        
            switch (doorState)
            {
                case DoorState.Close:
                    Open();
                    break;

                case DoorState.Open:
                    Close();
                    break;
            }
        
        }
       
    }

    public void OnDisplay()
    {
        displayText.text = "Door \n (" + myDoor.ToString() + ")";
        DText.SetActive(true);
        outlineComp.enabled = true;
    }

    #endregion

    #region On Trigger Methods

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key"))
        {
            Destroy(other.gameObject);

            myDoor = DoorType.Unlocked;
    
        }
        
        if (other.CompareTag("Player"))
        {
            //Add text
            pState.text = "Player Detected";
        }
       

    }

    private void OnTriggerExit(Collider other)
    {

        
        if (other.CompareTag("Player"))
        {
            //remove text
            pState.text = "Player Exited";
        }

    }

    #endregion
}
