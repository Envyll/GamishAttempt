using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    
    public void RunErase()
    {
        SaveSystem.Delete();
        SceneManager.LoadScene("GP scene");
    }

    public void RunStart()
    {
        SceneManager.LoadScene("GP scene");
    }

    public void RunLeave()
    {
        SceneManager.LoadScene("Main menu");
    }

    public void RunExit()
    {
        Application.Quit();
    }
}
