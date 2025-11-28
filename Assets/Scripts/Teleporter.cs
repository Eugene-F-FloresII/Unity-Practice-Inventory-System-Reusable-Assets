using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Teleporter : MonoBehaviour, IInteractable
{
    [Header("Reference")]
    [SerializeField] TextMeshProUGUI textDisplay;
    [SerializeField] GameObject Dtext;

    [Header("Preference")]
    [SerializeField] int SceneNumber;
    [SerializeField] string Message;

    private Outline outlineComp;
   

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


    #region Interaction
    public void OnInteract()
    {
        SceneManager.LoadScene(SceneNumber);
    }

    public void OnDisplay()
    {
        textDisplay.text = Message;
        Dtext.gameObject.SetActive(true);
        outlineComp.enabled = true;
    }

    #endregion 


}
