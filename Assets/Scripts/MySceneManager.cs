using UnityEngine;
using UnityEngine.SceneManagement;


public class MySceneManager : MonoBehaviour
{
    public static MySceneManager instance;

    void Awake()
    {
        if (instance == null)    
        {
            instance = this; 
        }
        else if (instance != this)  
        {
            Destroy(gameObject);
            instance = this;  
        }

        DontDestroyOnLoad(gameObject); 
    }

    public void LoadNewScene(int scenenumber)
    {
        SceneManager.LoadScene(scenenumber);
    }

    public void OnExit()
    {
        Application.Quit();
    }

}