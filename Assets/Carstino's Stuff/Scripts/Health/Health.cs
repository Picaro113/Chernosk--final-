using UnityEngine;

[CreateAssetMenu(fileName = "Health_Manager", menuName = "Health_Manager/Health_Manager")]
public class Health : ScriptableObject
{
    public float health;

    public void onDamaged(float damage)
    {
        health -= damage;
    }

    public void onHeal(float heal)
    {
        health += heal;
    }
}
