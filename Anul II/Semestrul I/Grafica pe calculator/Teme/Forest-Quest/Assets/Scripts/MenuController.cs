using UnityEngine;
public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        ForestQuestBootstrap.StartGame();
    }

    public void BackToMenu()
    {
        ForestQuestBootstrap.ShowMenu();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
