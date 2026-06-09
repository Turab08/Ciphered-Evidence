using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public MouseLook mouseLook;
  
    public GameObject infoPanel;
    public GameObject keypadPanel;
   
    public TMP_Text itemTitle;
    public TMP_Text itemInfo;

    // Keep track of the currently active item data
    private ItemData currentItem;

    void Awake() {
        Instance = this;    
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HideInfo();
            HideKeyPad();
        }
    }

    // Pass the entire ItemData asset instead of just text strings
    public void ShowInfo(ItemData item)
    {
        if (item == null) return;

        currentItem = item; // Store it so HideInfo can access it
        infoPanel.SetActive(true);

        itemTitle.text = item.itemName;
        itemInfo.text = item.itemDescription;

        mouseLook.mouseSensitivity = 0f;
    }

    public void HideInfo()
    {
        // Only run the evaluation if the panel was actually open and tracking an item
        if (infoPanel.activeSelf && currentItem != null)
        {
            EvidenceEvaluator.Instance.DisplayAIEvaluation(currentItem);
        }

        infoPanel.SetActive(false);
        currentItem = null; // Clear the track data for the next interaction
        
        mouseLook.mouseSensitivity = 300f;
    }

    public void ShowKeyPad()
    {
        keypadPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None; 

        mouseLook.mouseSensitivity = 0f;
    }

    public void HideKeyPad()
    {
        keypadPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked; 

        mouseLook.mouseSensitivity = 300f;
    }
}