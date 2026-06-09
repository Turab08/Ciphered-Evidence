using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Keypad : MonoBehaviour
{
    public TMP_Text currentNumber;
    public string answer;
    public int maxDigits = 3;

    public void EnterKey(string input)
    {
        currentNumber.text += input;

        if (currentNumber.text == answer)
        {
            CorrectText();
        }

        if (currentNumber.text.Length >= maxDigits)
        {
            Invoke("ClearText", 0.2f);
        }
    }

    void CorrectText()
    {
        currentNumber.color = Color.green;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void ClearText()
    {
        currentNumber.text = "";
    }
}
