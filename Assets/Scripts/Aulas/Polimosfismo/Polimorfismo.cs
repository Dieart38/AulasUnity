using UnityEngine;

public class Polimorfismo : MonoBehaviour
{
    // Polimorfismo é um conceito de programação orientada a objetos onde métodos com o mesmo nome podem ter comportamentos diferentes dependendo do objeto que os invoca.



}

public class MyCharacter : Polimorfismo
{
    public string name;
    public int level;
    public float health;


    public virtual void Speak()
    {
        Debug.Log("MyCharacter says: Hello!");
    }
}
