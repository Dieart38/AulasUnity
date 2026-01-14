using UnityEngine;


public class TranslateRotationControl : MonoBehaviour
{
    public float speed = 5f;
    public float rotation;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Translate();
        Rotate();

    }

    public void Translate()
    {   // Movimento de translação baseado na entrada do teclado
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.back * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
    }

    public void Rotate()
    {   // Movimento de rotação baseado na entrada do teclado
        if (Input.GetKey(KeyCode.Q))
        {
            transform.Rotate(Vector3.up * -rotation * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            transform.Rotate(Vector3.up * rotation * Time.deltaTime);
        }
    }
}
