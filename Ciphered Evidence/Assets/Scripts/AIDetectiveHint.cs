using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class AIDetectiveHint : MonoBehaviour
{
    public static AIDetectiveHint Instance { get; private set; }

    [Header("UI Components")]
    public TextMeshProUGUI monologueTextField;
    public float typingSpeed = 0.04f;

    [Header("Game Data")]
    public List<ItemData> discoveredItems = new List<ItemData>();
    
    [Header("Pre-written Hints (The Illusion)")]
    [TextArea(3,10)]
    public List<string> genericHints = new List<string> {
        "The shadows in this room... they hide more than just dust.",
        "Everything has a pattern. I just need to see it.",
        "The silence here is deafening. Someone was in a hurry.",
        "A detective is just a man who looks at the same things as everyone else, but sees something different."
    };

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void CheckMilestone()
    {
        // Trigger a realization every 3 items
        if (discoveredItems.Count > 0 && discoveredItems.Count % 3 == 0)
        {
            TriggerRealization();
        }
    }

    public void TriggerRealization()
    {
        StopAllCoroutines(); // Stop previous typing
        string hint = GetSmartHint();
        StartCoroutine(TypewriterEffect(hint));
    }

    private string GetSmartHint()
    {
        // 1. Check for specific item combinations first (The "Aha!" moment)
        if (HasItem("Clock") && HasItem("Kettle"))
        {
            return "The time written in the journal... it matches the stopped clock. This wasn't an accident.";
        }

        if (HasItem("Key") && HasItem("Safe"))
        {
            return "The key is cold, but the safe is locked tight. One belongs to the other.";
        }

        // 2. If no specific combo is found, pick a random moody hint
        int randomIndex = Random.Range(0, genericHints.Count);
        return genericHints[randomIndex];
    }

    private bool HasItem(string name)
    {
        return discoveredItems.Exists(item => item.itemName.ToLower().Contains(name.ToLower()));
    }

    IEnumerator TypewriterEffect(string text)
    {
        monologueTextField.text = "";
        // Optional: Add a "Thinking..." delay to simulate 'AI' processing
        monologueTextField.text = ". . .";
        yield return new WaitForSeconds(1f);
        monologueTextField.text = "";

        foreach (char letter in text.ToCharArray())
        {
            monologueTextField.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}