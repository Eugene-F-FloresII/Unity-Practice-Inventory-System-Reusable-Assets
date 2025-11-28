using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Key : MonoBehaviour, IInteractable
{
    public static Key Instance;

    
    [Header("Reference")]
    [SerializeField] TextMeshProUGUI textDisplay;
    [SerializeField] GameObject Dtext;
 
   

    private Outline outlineComp;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;
    }

    private void Start()
    {
        Dtext.gameObject.SetActive(false);
        outlineComp = GetComponent<Outline>();
    }

    private void Update()
    {
        Dtext.gameObject.SetActive(false);
        outlineComp.enabled = false;
    }

    #region Key Interaction
    public void OnInteract()
    {

        Destroy(gameObject);
   
        DoorController.Instance.Unlocked();

        //Play Sound

        GameAudio.Instance.PlayAudio(0);
    }

    public void OnDisplay()
    {
        textDisplay.text = "Key";
        Dtext.gameObject.SetActive(true);
        outlineComp.enabled = true;
    }

    #endregion
}
