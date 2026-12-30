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
        SceneManager.LoadScene("Level2");
    }
    public void OnLevel3ButtonClicked()
    {
        // 第三关场景还没做，选关界面里的 Level3 按钮已经设为不可点击
    }
}
