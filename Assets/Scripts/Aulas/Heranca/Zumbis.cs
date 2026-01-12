using UnityEngine;

public class Zumbis : Enemy
{
    void Start()
    {
        Enemy zumbi = new Enemy();
        zumbi.TakeDamage(50); // Zumbi recebe 50 de dano
        zumbi.Attack(); // Zumbi ataca
    }
}
