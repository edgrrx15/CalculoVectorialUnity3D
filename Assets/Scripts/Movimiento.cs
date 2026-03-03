using UnityEngine;

public class Movimiento : MonoBehaviour
{
    public CharacterController controlador;
    public Camara CambioCamara;
    public float velocidad = 10f;
    public float gravedad = -9.81f;
    public float velocidadRotacion = 10f;
    public float alturaSalto = .8f;
    public Animator animador;

    Vector3 velocidadAbajo;

    void Update()
    {
        // INTEGRACIÓN NUMÉRICA (aproximación de integral)
        // v(t+Δt) = v(t) + aΔt
        if (controlador.isGrounded && velocidadAbajo.y < 0)
            velocidadAbajo.y = -2f;

        if (Input.GetButtonDown("Jump") && controlador.isGrounded)
        {
            // Fórmula derivada de cinemática (movimiento vertical)
            velocidadAbajo.y = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }

        //Aqui se obtiene el input del teclado para el movimiento horizontal y vertical
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        //vector 3 es una estructura que representa un punto o dirección en el espacio tridimensional (x, y, z)
        Vector3 mover = Vector3.zero; //zero representa el vector nulo (0, 0, 0)

        if (animador != null)
        {
            // MAGNITUD (Tema: norma vectorial)
            float velocidadMovimiento = Mathf.Clamp01(Mathf.Abs(x) + Mathf.Abs(z));
            animador.SetFloat("Velocidad", velocidadMovimiento);
        }

        if (CambioCamara != null && CambioCamara.esPrimeraPersona)
        {
            // COMBINACIÓN LINEAL DE VECTORES
            // (Tema: suma y multiplicación escalar)
            mover = transform.right * x + transform.forward * z;
        }

        else
        {
            Transform camara = Camera.main.transform;

            Vector3 camForward = camara.forward;
            Vector3 camRight = camara.right;

            // PROYECCIÓN SOBRE PLANO (eliminación componente Y)
            camForward.y = 0f; // Eliminar componente vertical para movimiento horizontal
            camRight.y = 0f; // Eliminar componente vertical para movimiento horizontal

            // NORMALIZACIÓN (Tema: vector unitario)
            //  Se saca la magnitud para luego dividir el vector por su magnitud y obtener un vector unitario
            //  Se usa ese vector unitario para mantener la dirección pero con una magnitud de 1, lo que permite controlar la velocidad de movimiento de manera consistente
            camForward.Normalize();
            camRight.Normalize();

            // COMBINACIÓN LINEAL
            mover = camRight * x + camForward * z;

            // MAGNITUD (Tema: norma)
            if (mover.magnitude > 0.1f)
            {
                // Dirección del movimiento (Tema: vector dirección)
                Quaternion rotacionObjetivo = Quaternion.LookRotation(mover);

                // INTERPOLACIÓN ANGULAR
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadRotacion * Time.deltaTime);
            }
        }

        // INTEGRACIÓN DISCRETA (aproximación de integral)
        controlador.Move(mover * velocidad * Time.deltaTime);


        //Hace calculos para la gravedad y el salto, aplicando la fórmula de movimiento vertical para actualizar la velocidad y posición del personaje.
        // v = v + aΔt
        velocidadAbajo.y += gravedad * Time.deltaTime;

        //EL MOVE del CharacterController se encarga de mover al personaje en función de la velocidad calculada,
        //aplicando la fórmula de movimiento rectilíneo uniforme para actualizar la posición del personaje.
        // p = p + vΔt
        controlador.Move(velocidadAbajo * Time.deltaTime);
    }
}