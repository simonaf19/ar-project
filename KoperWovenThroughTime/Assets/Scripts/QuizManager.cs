using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class QandA
    {
        public string Question;
        public bool IsTrue;
    }

    public List<QandA> QandAList;
    public int CurrentQuestion;

    public TextMeshProUGUI QuestionText;
    public TextMeshProUGUI ScoreTxt;

    public GameObject TrueButton;
    public GameObject FalseButton;

    public GameObject QuizPanel;
    public GameObject OverPanel;

    int totalQuestions = 0;
    public int score;

    private void Start()
    {
        totalQuestions = QandAList.Count;
        OverPanel.SetActive(false);
        generateQuestion();
    }

    public void Correct()
    {
        score += 1;
        StartCoroutine(NextDelayed());
    }

    public void Wrong()
    {
        StartCoroutine(NextDelayed());
    }

    public void GameOver()
    {
        QuizPanel.SetActive(false);
        OverPanel.SetActive(true);
        ScoreTxt.text = "Result: " + score + "/" + totalQuestions; 
    }
    IEnumerator NextDelayed()
    {
        yield return new WaitForSeconds(1.5f);

        TrueButton.GetComponent<QAnswers>().ResetColor();
        FalseButton.GetComponent<QAnswers>().ResetColor();

        QandAList.RemoveAt(CurrentQuestion);

        if (QandAList.Count > 0)
        {
            CurrentQuestion = Random.Range(0, QandAList.Count);

            QuestionText.text = QandAList[CurrentQuestion].Question;

            bool correctAnswer = QandAList[CurrentQuestion].IsTrue;

            TrueButton.GetComponent<QAnswers>().IsCorrect = correctAnswer;
            FalseButton.GetComponent<QAnswers>().IsCorrect = !correctAnswer;
        }
        else
        {
            Debug.Log("Out of questions");
            GameOver();
        }
    }
    void generateQuestion()
    {
        if (QandAList.Count > 0)
        {
            CurrentQuestion = Random.Range(0, QandAList.Count);

            QuestionText.text = QandAList[CurrentQuestion].Question;

            bool correctAnswer = QandAList[CurrentQuestion].IsTrue;

            TrueButton.GetComponent<QAnswers>().IsCorrect = correctAnswer;
            FalseButton.GetComponent<QAnswers>().IsCorrect = !correctAnswer;

            
        }
        else
        {
            Debug.Log("Out of questions");
            GameOver();
        }
    }
}
