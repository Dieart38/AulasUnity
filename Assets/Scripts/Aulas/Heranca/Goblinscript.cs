using UnityEngine;

public class Goblinscript : Enemy
{
    void Start()
    {
        Enemy goblin = new Enemy();
        goblin.TakeDamage(30); // Goblin recebe 30 de dano
        goblin.Attack(); // Goblin ataca
    }
}
