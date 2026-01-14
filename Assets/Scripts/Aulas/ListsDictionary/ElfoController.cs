using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting; // Necessário para usar List
public class ElfoController : MonoBehaviour
{
    
    public List<Elfo> elfos = new List<Elfo>();

    Dictionary<string, Elfo> Elfo = new Dictionary<string, Elfo>();

    void Start()
    {
        //usingList();
        UsingDictionary();
    }

    public void usingList()
    {
        // list é uma coleção ordenada de elementos que permite duplicatas. Uma lista é útil quando você precisa manter a ordem dos elementos ou quando deseja acessar elementos por índice.
        // Adicionando elfos à lista
        elfos.Add(new Elfo("Legolas", 10));
        elfos.Add(new Elfo("Elrond", 20));
        elfos.Add(new Elfo("Galadriel", 30));

        // Acessando elfos na lista
        foreach (Elfo elfo in elfos)
        {
            Debug.Log("Elfo Name: " + elfo.Name + ", Level: " + elfo.Level);
        }
    }

    public void UsingDictionary()
    {
        // dictionary é uma coleção de pares chave-valor que permite acesso rápido aos valores com base em suas chaves. Um dicionário é útil quando você precisa procurar valores rapidamente usando uma chave exclusiva.
        
        Elfo elfo1 = new Elfo("Thranduil", 15);
        Elfo elfo2 = new Elfo("Celeborn", 25); 
        Elfo elfo3 = new Elfo("Círdan", 35);

        // Adicionando elfos ao dicionário com o nome como chave
        Elfo.Add("Guerreiro", elfo1);
        Elfo.Add("Arqueiro", elfo2);
        Elfo.Add("Mago", elfo3);

        Elfo elfo4 = Elfo["Arqueiro"];
        Elfo elfo5 = null;

        if (Elfo.TryGetValue("Mago", out elfo3))
        {
            Debug.Log("Elfo Name: " + elfo3.Name + ", Level: " + elfo3.Level);
        }
        else
        {
            Debug.Log("Elfo não encontrado no dicionário.");
        }


    }
}