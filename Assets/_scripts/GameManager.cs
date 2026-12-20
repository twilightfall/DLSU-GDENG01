using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Levels
{
    Lobby,
    Teleporters
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] GameObject playerObject;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += SetStartPosition;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= SetStartPosition;
    }

    internal void Warp(Levels level)
    {
        SceneManager.LoadScene(level.ToString());
    }

    void SetStartPosition(Scene scene, LoadSceneMode mode)
    {
        playerObject.transform.position = GameObject.FindGameObjectWithTag("StartPosition").transform.position;
    }
}
