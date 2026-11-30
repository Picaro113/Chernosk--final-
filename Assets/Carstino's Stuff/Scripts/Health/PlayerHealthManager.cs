using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealthManager : MonoBehaviour
{
    Scene scene;

    public Health healthManager;

    public void Start()
    {
        scene = SceneManager.GetActiveScene();
        healthManager.health = 100;
    }

    public void Update()
    {
        if (healthManager != null)
        {
            if (healthManager.health <= 0)
            {
                SceneManager.LoadScene(scene.name, LoadSceneMode.Single);
            }
        }
        Debug.Log(healthManager.health + " this is the players health");
    }
}
