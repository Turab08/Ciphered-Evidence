using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public ItemData itemData;

    public void Interact()
    {
        if (itemData != null)
        {
            UIManager.Instance.ShowInfo(itemData.itemName, itemData.itemDescription);
        }
    }
}
