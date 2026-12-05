using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : Singleton<SceneLoad>
{
    [Header("Tên các sence")]
    [SerializeField] private string mainMenuScene = "Main Menu";
    [SerializeField] private string levelListScene = "Level List";
    [SerializeField] private string endScene = "End Game";
    [SerializeField] private string[] levelScenes;
    public string SceneName()
    { 
        return levelListScene;
    }

    public int LevelCount
    {
        get { return levelScenes.Length; }
    }

    public bool IsMainMenu(string _sceneName)
    {
        return _sceneName == mainMenuScene;
    }

    public bool IsLevelList(string _sceneName)
    {
        return _sceneName == levelListScene;
    }

    public bool IsEndScene(string _sceneName)
    {
        return _sceneName == endScene;
    }
    
    public int GetLevelIndex(string _sceneName)
    {
        return Array.IndexOf(levelScenes, _sceneName);
    }

    public int CurrentLevelIndex()
    {
        return GetLevelIndex(SceneManager.GetActiveScene().name);
    }

    public void LoadMenu()
    {
        Load(mainMenuScene);
    }

    public void LoadLevelList()
    {
        Load(levelListScene);
    }

    public void LoadEndScene()
    {
        Load(endScene);
    }

    public void LoadLevelScene(int _index)
    {
        if(_index < 0 || _index >= levelScenes.Length)
        {
            Debug.Log($"Không có level index: {_index}");
            return;
        }

        Load(levelScenes[_index]);
    }

    private void Load(string _sceneName)
    {
        Time.timeScale = 1f; // Thời gian chuyển scene (nhớ làm transition)
        SceneManager.LoadScene(_sceneName);
    }

    public void QuitGame()
    {
        Debug.Log($"Thoát game");
        Application.Quit();
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
