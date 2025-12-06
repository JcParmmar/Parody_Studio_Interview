using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        if (Instance && Instance != this) Destroy(this);
        else Instance = this;
    }

    public Action OnGameOver;
    public Action<GameObject> OnCubeCollected;
    public List<GameObject> collectables = new List<GameObject>();

    [Header("UI Elements")] 
    public GameObject homePage;
    public GameObject gameOverPage;
    public TMP_Text timerText;
    public TMP_Text cubeCountText;
    public TMP_Text totalCountText;
    public Button retryButton;
    public Button restartButton;
    public Button exitButton;
    private int _collectedCubeCount;

    public bool isGameStart = true;
    public float timer = 120;

    private void Start()
    {
        OnCubeCollected += OnCollectCube;
        OnGameOver += OnGameOver_Method;
        
        retryButton.onClick.AddListener(RestartGame);
        restartButton.onClick.AddListener(RestartGame);
        
        exitButton.onClick.AddListener(ExitGame);
        
        timerText.text = "Timer: " + timer.ToString("000");
        cubeCountText.text = "Collected Cube: " + _collectedCubeCount;
        
        OnGameStart_Method();
    }

    private void OnDestroy()
    {
        OnCubeCollected -= OnCubeCollected;
        OnGameOver -= OnGameOver_Method;
    }

    public void AddCollectable(GameObject collectable)
    {
        if(!collectables.Contains(collectable))
            collectables.Add(collectable);
    }

    private void OnCollectCube(GameObject cube)
    {
        _collectedCubeCount++;
        cubeCountText.text = "Collected Cube: " + _collectedCubeCount;
        totalCountText.text = "Total Collected Cube: " + _collectedCubeCount;
        
        if (_collectedCubeCount >= collectables.Count)
        {
            OnGameOver?.Invoke();
        }
    }

    private void OnGameOver_Method()
    {
        isGameStart = false;
        totalCountText.text = "Total Collected Cube: " + _collectedCubeCount;
        
        gameOverPage.SetActive(true);
        homePage.SetActive(false);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ExitGame()
    {
        Application.Quit();
    }

    private void OnGameStart_Method()
    {
        isGameStart = true;
        StartCoroutine(StartTimer());
    }

    private IEnumerator StartTimer()
    {
        while (timer > 0)
        {
            yield return new WaitForSeconds(1);
            timer--;
            timerText.text = "Timer: " + timer.ToString("000");
        }
        
        OnGameOver?.Invoke();
    }
}
