using UnityEngine;

public class Orc : MyCharacter
{
    void Start()
    {
        Speak(); // Chama o método Speak do Orc
    }
    public override void Speak()
    {
        Debug.Log("Um Humano podre");
    }
}
