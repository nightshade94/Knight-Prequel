using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene(1); // Replace with your actual game scene name
    }

    public void ExitGame()
    {
        // Logic to exit the game
        Debug.Log("Game Exited");
        Application.Quit();
    }

    public void BackToMainMenu()
    {
        // Logic to return to the main menu
        Debug.Log("Returned to Main Menu");
        SceneManager.LoadScene(0); // Replace with your actual main menu scene name
    }
}
