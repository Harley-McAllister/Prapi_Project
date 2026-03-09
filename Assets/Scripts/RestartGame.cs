using UnityEngine;

public class Restartgame : MonoBehaviour
{
    public void GameRestart()
    {
        Debug.Log("This should have restarted you lazy shit");
        GameManager.instance.RestartGame();
    }
    
}
