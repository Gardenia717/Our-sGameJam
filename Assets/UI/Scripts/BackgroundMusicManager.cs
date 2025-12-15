using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgroundMusicManager : MonoBehaviour
{
    private static BackgroundMusicManager instance;
    private AudioSource audioSource;
    private void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);  // 销毁新创建的实例
            return;  // 返回，避免继续执行后续代码
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (GetCurrentScene() != "LevelSelectScene" && GetCurrentScene() != "MainMenuScene")
        {
            audioSource.Stop();  // 停止播放音乐
        }
    }
    string GetCurrentScene()
    {
        return SceneManager.GetActiveScene().name;
    } 
}
