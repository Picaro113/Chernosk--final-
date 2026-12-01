using UnityEngine;

public class EnemyHealthManager : MonoBehaviour
{
    public Health enemyHealth;

    public void Start()
    {
        enemyHealth.health = 100;
    }

    public void Update()
    {
        if (enemyHealth.health <= 0)
        {
            Destroy(gameObject);
        }
    }

}
