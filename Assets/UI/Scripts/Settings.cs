using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{

    private bool open;
    [SerializeField] private AudioSource bgmSound;
    [SerializeField] private GameObject SettingsPanel;
    [SerializeField] private Slider volumeSlider;

    private void Awake()
    {
        open = false;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1.0f;
    }

    private void Start()
    {
        Cursor.visible = false;
        volumeSlider.value = bgmSound.volume;
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ActiveCanvas();
    }

    public void ActiveCanvas()
    {
        open = !open;
        SettingsPanel.SetActive(open);   
        Time.timeScale = open ? 0 : 1;
        Cursor.visible = open;
        if (open)
             bgmSound.Pause();
        else
            bgmSound.Play();
    }

    public void OnMenuButtonClicked()
    {
        SceneManager.LoadScene("LevelSelectScene");
    }
    public void OnRestartButtonClicked()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }
    void OnVolumeChanged(float value)
    {
        bgmSound.volume = value;
    }
}
