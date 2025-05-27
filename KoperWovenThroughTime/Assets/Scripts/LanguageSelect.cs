using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LanguageSelect : MonoBehaviour
{
    public void SelectEnglish() 
    {
        PlayerPrefs.SetString("SelectedLanguage", "en");
        PlayerPrefs.Save();
        SceneManager.LoadScene("Project");
    }

    public void SelectSlovenian()
    {
        PlayerPrefs.SetString("SelectedLanguage", "si");
        PlayerPrefs.Save();
        SceneManager.LoadScene("Project");
    }
   
}
