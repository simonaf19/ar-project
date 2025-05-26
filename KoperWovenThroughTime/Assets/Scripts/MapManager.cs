using UnityEngine;
using UnityEngine.SceneManagement;



public class MapManager : MonoBehaviour
{
    public static MapManager Instance;




    public GameObject mapButton;




    public GameObject mapPicture;
    public GameObject mapaCartoon;
    public GameObject crossLuka;
    public GameObject crossTitov;
    public GameObject crossBrolo;
    public GameObject crossSvetilnik;
    public GameObject crossMuda;

    public GameObject quizPrompt;

    public void ShowQuiz(string location)
    {
        if (location.ToLower() == "titov" && quizPrompt != null)
        {
            quizPrompt.SetActive(true);
        }
    }
    public void HideQuiz(string location)
    {
        if (quizPrompt != null)
        {
            quizPrompt.SetActive(false);
        }
    }

    public void LoadQuizScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("QuizScene");
    }


    void Awake()
    {
        Instance = this;
    }




    public void ShowMapAndCross(string location)
    {
        //EnableCross(location);
        if (mapaCartoon != null)
            mapaCartoon.SetActive(true);
    }


    public void ShowFullMap()
    {
        if (mapPicture != null)
            mapPicture.SetActive(true);




        //re-showing only crosses that are previously activated


        //  .activeself - local active state of the GameObject
        if (crossLuka.activeSelf) crossLuka.SetActive(true);
        if (crossTitov.activeSelf) crossTitov.SetActive(true);
        if (crossBrolo.activeSelf) crossBrolo.SetActive(true);
        if (crossSvetilnik.activeSelf) crossSvetilnik.SetActive(true);
        if (crossMuda.activeSelf) crossMuda.SetActive(true);
    }




    public void EnableCross(string location)
    {
        if (mapaCartoon != null)
            mapaCartoon.SetActive(true);

        switch (location.ToLower())
        {
            case "luka":
                if (crossLuka != null) crossLuka.SetActive(true);
                break;
            case "titov":
                if (crossTitov != null) crossTitov.SetActive(true);
                ShowQuiz(location);
                break;
            case "brolo":
                if (crossBrolo != null) crossBrolo.SetActive(true);
                break;
            case "svetilnik":
                if (crossSvetilnik != null) crossSvetilnik.SetActive(true);
                break;
            case "muda":
                if (crossMuda != null) crossMuda.SetActive(true);
                break;




        }

        
    }








}




