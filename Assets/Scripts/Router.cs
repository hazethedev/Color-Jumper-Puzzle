using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Router : MonoBehaviour
{
    void Awake()
    {
        if (JSONDataManager.Instance.data.inGameLevel >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(Random.Range(2, SceneManager.sceneCountInBuildSettings));
        }
        else
        {
            SceneManager.LoadScene(JSONDataManager.Instance.data.inGameLevel);
        }
    }
}
