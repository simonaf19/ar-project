using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QAnswers : MonoBehaviour
{
    public bool IsCorrect = false;
    public QuizManager quizManager;

    private Button button;
    private Color originalColor;

    private void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            originalColor = button.image.color;
        }
    }

    public void Answer()
    {
        if (IsCorrect)
        {
            Debug.Log("Correct answer");
            SetButtonColor(Color.green);
            quizManager.Correct();
        }
        else
        {
            Debug.Log("Wrong answer");
            SetButtonColor(Color.red);
            quizManager.Wrong();
        }
    }

    private void SetButtonColor(Color color)
    {
        if (button != null)
        {
            button.image.color = color;
        }
    }

    public void ResetColor()
    {
        if (button != null)
        {
            button.image.color = originalColor;
        }
    }

}

