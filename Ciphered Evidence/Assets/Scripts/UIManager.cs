using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
  
    public GameObject infoPanel;
   
    public TMP_Text itemTitle;
    public TMP_Text itemInfo;

    void Awake() {
        Instance = this;    
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            HideInfo();
        }
    }

    public void ShowInfo(string title, string info)
    {
        infoPanel.SetActive(true);

        itemTitle.text = title;
        itemInfo.text = info;

        Time.timeScale = 0;
    }

    public void HideInfo()
    {
        infoPanel.SetActive(false);
        
        Time.timeScale = 1;
    }
}
