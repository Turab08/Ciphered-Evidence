using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class EvidenceEvaluator : MonoBehaviour
{
    public static EvidenceEvaluator Instance { get; private set; }

    public TextMeshProUGUI monologueTextField;
    
    [Header("Settings")]
    public float textDisplayDuration = 4f; // How many seconds the text stays on screen

    private List<string> realEvidenceVariants = new List<string> {
        "This information is true.",
        "This evidence looks real.",
        "This clue is authentic.",
        "The data is verified as correct.",
        "This object is genuine."
    };

    private List<string> fakeEvidenceVariants = new List<string> {
        "This information is not true.",
        "This evidence does not look real.",
        "This clue is fabricated.",
        "The data is verified as false.",
        "This object is artificial."
    };

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    public void DisplayAIEvaluation(ItemData item)
    {
        // Stop any clearing process currently running from a previous item
        StopAllCoroutines();

        string chosenText = "";

        if (item.isRealEvidence)
        {
            int randomIndex = Random.Range(0, realEvidenceVariants.Count);
            chosenText = realEvidenceVariants[randomIndex];
        }
        else
        {
            int randomIndex = Random.Range(0, fakeEvidenceVariants.Count);
            chosenText = fakeEvidenceVariants[randomIndex];
        }

        // Show the text and start the countdown timer to hide it
        StartCoroutine(ShowAndHideText(chosenText));
    }

    private IEnumerator ShowAndHideText(string text)
    {
        monologueTextField.text = text;

        // Wait on screen for your duration (e.g., 4 seconds)
        yield return new WaitForSeconds(textDisplayDuration);

        // Wipe the text field completely clean
        monologueTextField.text = "";
    }
}