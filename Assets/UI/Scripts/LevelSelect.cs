using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
   public void OnBackButtonClicked()
    {
        SceneManager.LoadScene("MainMenuScene");
    }
    public void OnLevel1ButtonClicked()
    {
        SceneManager.LoadScene("Level1");
    }
    public void OnLevel2ButtonClicked()
    {
       
    }
    public void OnLevel3ButtonClicked()
    {
        
    }
}
