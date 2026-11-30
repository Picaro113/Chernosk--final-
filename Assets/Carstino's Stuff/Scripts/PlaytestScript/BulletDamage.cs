using UnityEngine;
using UnityEngine.SceneManagement;

public class BulletDamage : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (other.GetComponent<PlayerHealthManager>() != null)
            {
                other.GetComponent<PlayerHealthManager>().healthManager.onDamaged(10);
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject, 5);
        }
    }
}
