using UnityEngine;

using UnityEngine.SceneManagement;

public class GameStarter : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
    
    }
    
	public void StartGame()
	{
		SceneManager.LoadScene("demo");
        Time.timeScale = 1f;
	}
}
