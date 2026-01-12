using UnityEngine;

public class Tavern : MonoBehaviour
{
    public MyCharacter [] Personagen;//Array de personagens
    void Start()
    {
        Personagen = new MyCharacter[2];
        Personagen[0] = new Orc();
        Personagen[1] = new Man();

        EnterTaver();


        
    }
    public void EnterTaver()
    {
        foreach (MyCharacter character in Personagen)
        {
            character.Speak();
        }
    }

}
