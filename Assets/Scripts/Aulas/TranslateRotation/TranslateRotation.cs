using System;
using UnityEngine;

public class TranslateRotation : MonoBehaviour
{
    public float speed = 5f;
   // 1. Crie uma variável pública usando o tipo do seu Enum
    public Direction selectedDirection; 

    // Ocultando a variável Vector3 antiga ou usando-a internamente
    private Vector3 directionVector;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //TranslacaoSimples();
        RotacaHelice();
        

    }

    // rotacionar tipo uma hélice
    public void RotacaHelice()
    {// Converter a escolha do Enum para um Vector3 real
        directionVector = GetVectorFromEnum(selectedDirection);

        transform.Rotate(directionVector * speed * Time.deltaTime);

        // O switch agora usa a variável que aparece no Inspector
        switch (selectedDirection)
        {
            case Direction.UP:
                Debug.Log("Rotating UP");
                break;
            case Direction.DOWN:
                Debug.Log("Rotating DOWN");
                break;
            case Direction.LEFT:
                Debug.Log("Rotating LEFT");
                break;
            case Direction.RIGHT:
                Debug.Log("Rotating RIGHT");
                break;
            case Direction.FORWARD:
                Debug.Log("Rotating FORWARD");
                break;
            case Direction.BACK:
                Debug.Log("Rotating BACK");
                break;
        }
    }

    private Vector3 GetVectorFromEnum(Direction dir)
    {
        switch (dir)
        {
            case Direction.UP: return Vector3.up;
            case Direction.DOWN: return Vector3.down;
            case Direction.LEFT: return Vector3.left;
            case Direction.RIGHT: return Vector3.right;
            case Direction.FORWARD: return Vector3.forward;
            case Direction.BACK: return Vector3.back;
            default: return Vector3.zero;
        }
    }

    public enum Direction
    {
        UP,
        DOWN,
        LEFT,
        RIGHT,
        FORWARD,
        BACK
    }
}