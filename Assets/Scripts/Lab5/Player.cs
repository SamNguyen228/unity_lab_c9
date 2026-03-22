using UnityEngine;

public class Player : MonoBehaviour
{
    public GameConfig config;

    void Start()
    {
        Debug.Log("HP: " + config.maxHealth);
        Debug.Log("Speed: " + config.moveSpeed);
        Debug.Log("Damage: " + config.damage);
    }
}