using UnityEngine;

public class TranslateRotationControll : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 100f; // Nome mais claro para a variável

    void Update()
    {
        Mover();
        Rotacionar();
    }

    void Mover()
    {
        // Pega entrada de A/D ou Setas Esq/Dir (valor entre -1 e 1)
        float moverHorizontal = Input.GetAxis("Horizontal"); 
        // Pega entrada de W/S ou Setas Cima/Baixo (valor entre -1 e 1)
        float moverVertical = Input.GetAxis("Vertical");

        Vector3 direcao = new Vector3(moverHorizontal, 0, moverVertical);
        
        // Move o objeto
        transform.Translate(direcao * speed * Time.deltaTime);
    }

    void Rotacionar()
    {
        // Se quiser manter o Q e E para rotação como no seu original:
        float giro = 0;
        if (Input.GetKey(KeyCode.Q)) giro = -1;
        if (Input.GetKey(KeyCode.E)) giro = 1;

        transform.Rotate(Vector3.up * giro * rotationSpeed * Time.deltaTime);
    }
}
