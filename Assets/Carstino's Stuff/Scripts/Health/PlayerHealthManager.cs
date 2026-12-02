using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealthManager : MonoBehaviour
{
    Scene scene;

    public float health;

    public void Start()
    {
        scene = SceneManager.GetActiveScene();
        health = 100;
    }

    public void Update()
    {
        
    }

    public void onPlayerDamaged(float damage)
    {
        health -= damage;
        checkdeath();
    }

    public void checkdeath()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene(scene.name, LoadSceneMode.Single);
        }
        Debug.Log(health + " this is the players health");
    }    
}
