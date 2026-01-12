using UnityEngine;

public class Encapsulamento : MonoBehaviour
{
    // Encapsulamento é o conceito de esconder os detalhes internos de uma classe e expor apenas o necessário através de métodos públicos. no codigo abaixo, a classe Warrior encapsula a variável health, permitindo acesso controlado através da propriedade Health.

    public class Warrior

    {

         private int health; // Variável privada para armazenar a saúde do guerreiro

        public void Start()

        {
            Health = 110; // Inicializa a saúde do guerreiro
        }
        public int Health

        {
            // Propriedade para acessar e modificar a saúde do guerreiro
            get { return health; }

            set

            {
                // Garantir que a saúde esteja sempre entre 0 e 100
                if (value < 0)

                    health = 0;

                else if (value > 100)

                    health = 100;

                else

                    health = value;

                Die();

            }

        }

        public void Die() // Método para verificar se o guerreiro morreu

        {
            if (health <= 0)
            {
                Debug.Log("Warrior has died.");
                return;
            }
            

        }

    }
}
