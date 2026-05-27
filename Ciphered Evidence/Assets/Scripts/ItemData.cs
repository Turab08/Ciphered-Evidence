using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Items")]
public class ItemData : ScriptableObject
{
    public string itemName;

    [TextArea(3, 10)]
    public string itemDescription;

    public bool isRealEvidence;
}
