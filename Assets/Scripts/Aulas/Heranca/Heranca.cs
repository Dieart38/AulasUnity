using UnityEngine;

public class Heranca : MonoBehaviour
{
    // Herança é um conceito de programação orientada a objetos onde uma classe (subclasse) pode herdar propriedades e métodos de outra classe (superclasse). 

    
}
public class Enemy: Heranca
    {
        public int health = 100;
        // Método herdado da classe Heranca
        public void TakeDamage(int damage) // Método para o inimigo receber dano
        {
            health -= damage;
            Debug.Log("Enemy took " + damage + " damage. Remaining health: " + health);
        }

        // Método onde o inimigo ataca
        public void Attack()
        {
            Debug.Log("Enemy attacks!");
        }
    }
