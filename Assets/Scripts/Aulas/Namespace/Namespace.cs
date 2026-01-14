using UnityEngine;

// Namespaces são usados para organizar código e evitar conflitos de nomes entre classes, funções e variáveis. 
namespace Namespace{
    public class Namespace : MonoBehaviour
    {
        public void Start()
        {
            Debug.Log("Namespace example started.");
            anotherNamespace enemy2 = new anotherNamespace();

            
            Debug.Log("Enemy2 Speed: " + enemy2.speed + ", Damage: " + enemy2.damage);
        }
    }

    public class anotherNamespace 
    {
        public float speed = 5f;
        public int damage = 10;
    }
   

}
