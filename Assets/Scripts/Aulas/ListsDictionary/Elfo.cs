using UnityEngine;

public class Elfo : MonoBehaviour
{
    public string Name; // é um atributo para armazenar o nome do elfo
    public int Level; // é um atributo para armazenar o nível do elfo

    // Construtor para inicializar o elfo com nome e nível
    public Elfo(string name, int level)
    {
        Name = name;
        Level = level;
    }
}
