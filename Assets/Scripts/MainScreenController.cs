using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainScreenController : MonoBehaviour
{
    public void PlayGame() {
        SceneManager.LoadSceneAsync("SampleScene");
    }
    
    public void ExitGame() {
        Application.Quit();
    }
}
