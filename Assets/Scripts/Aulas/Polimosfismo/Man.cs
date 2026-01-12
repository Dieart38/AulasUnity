using UnityEngine;

public class Man : MyCharacter
{
    void Start()
    {
        Speak(); // Chama o método
    }
    public override void Speak()
    {
        Debug.Log("Um Orc miseravel grunhe!");
    }
}
