using UnityEngine;


public class AulaQuaternion : MonoBehaviour
{
    public Transform target;
    public Transform anotherTarget;
    private float timeCount = 4000f;

    // Quaternions são uma representação matemática usada para descrever rotações em 3D, evitando problemas como o gimbal lock que podem ocorrer com outras representações, como ângulos de Euler. Eles são amplamente utilizados em gráficos 3D e jogos para manipular a orientação de objetos de forma suave e eficiente.

    void Update()
    {
        //Debug.Log(Quaternion.identity); // Representa a rotação nula (sem rotação)

        // armazena a rotação atual do objeto
        Quaternion currentRotation = transform.rotation;

        // ao apertar space, o objeto rotaciona suavemente em direção ao anotherTarget
        if (Input.GetKey(KeyCode.Space))
        {
            Vector3 Pos = target.position - transform.position;
            transform.rotation = Quaternion.LookRotation(Pos); // Rotaciona o objeto para olhar na direção do alvo
            timeCount = timeCount + Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, anotherTarget.rotation, timeCount); // Interpola suavemente entre duas rotações


        }
        // ao soltar o space, o objeto volta a sua rotação original
        else
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, currentRotation, timeCount);
            timeCount = 4000f;
        }


    }
}


