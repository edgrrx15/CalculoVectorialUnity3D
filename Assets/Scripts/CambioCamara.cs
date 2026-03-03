using UnityEngine;

public class Camara : MonoBehaviour
{
    public Transform Player;
    public Transform posPrimer;

    public float sensibilidad = 200f;
    public float distanciaTercera = 4f;
    public float alturaTercera = 1.5f;

    [Header("Colisión de Cámara")]
    public LayerMask capaObstaculos;
    public float radioColision = 0.2f;

    private float rotacionX = 0f;
    private float rotacionY = 0f;

    public bool esPrimeraPersona = true;
    private float transicion = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (Player != null) rotacionY = Player.eulerAngles.y; // Inicializar rotación Y con la del jugador
        transicion = esPrimeraPersona ? 0f : 1f; // Asegurar que la transición comience en el estado correcto
    }

    void Update()
    {
        //Se obtiene el input del scroll del mouse para cambiar entre primera y tercera persona
        if (Input.GetAxis("Mouse ScrollWheel") > 0) esPrimeraPersona = true;
        if (Input.GetAxis("Mouse ScrollWheel") < 0) esPrimeraPersona = false;
    }

    void LateUpdate()
    {
        if (Player == null || posPrimer == null) return;

        // INTERPOLACIÓN LINEAL (Tema: combinación lineal de vectores)
        // El lerp funcona con una formula de interpolación lineal:
        // resultado = (1 - t) * valorInicial + t * valorFinal, donde t es el factor de interpolación que varía entre 0 y 1.
        // En este caso, se ajusta la transición hacia 0 para primera persona y hacia 1 para tercera persona, con una velocidad
        // de interpolación controlada por el multiplicador (10f * Time.deltaTime).
 
        transicion = Mathf.Lerp(transicion, esPrimeraPersona ? 0f : 1f, 10f * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * sensibilidad * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad * Time.deltaTime;

        rotacionX -= mouseY; // Invertir el movimiento vertical para una sensación más natural
        rotacionY += mouseX; // Rotación horizontal basada en el movimiento del mouse

        rotacionX = Mathf.Clamp(rotacionX, -45f, 60f);

        // -------- PRIMERA PERSONA --------
        // Representación vectorial en ℝ³ (Tema: Vector en el espacio tridimensional)
        Vector3 pos1ra = posPrimer.position;

        // Transformación de rotación en ℝ³ (Tema: Transformaciones vectoriales)

        // se usa el cuaternión para representar la rotación en 3D,
        // ya que evita problemas de Bloqueo del cardán y permite interpolaciones suaves entre rotaciones.
        // se calcula la rotación de la cámara en primera persona utilizando los ángulos de rotación acumulados (rotacionX y rotacionY)
        // para crear un cuaternión que representa la orientación de la cámara.
        Quaternion rot1ra = Quaternion.Euler(rotacionX, rotacionY, 0f);

        // si la transición es menor a 0.5, se aplica la rotación de la cámara al jugador para que el jugador gire con la cámara en primera persona.
        if (transicion < 0.5f)
        {
            // calcula la rotación del jugador en función de la rotación horizontal (rotacionY) para que el jugador gire con la cámara en primera persona.
            Player.rotation = Quaternion.Euler(0f, rotacionY, 0f);
        }



        // -------- TERCERA PERSONA --------
        Quaternion rotacionOrbita = Quaternion.Euler(rotacionX, rotacionY, 0);

        // Suma de vectores (Tema: suma vectorial)
        // el vector player.position representa la posición del jugador en el espacio, y se le suma un vector vertical (Vector3.up * alturaTercera)
        // para elevar el punto de mira a la altura deseada para la cámara en tercera persona.
        Vector3 puntoDeMira = Player.position + Vector3.up * alturaTercera;

        // Multiplicación escalar de vector (Tema: producto escalar por un escalar)
        // el vector (0, 0, -distanciaTercera) representa la dirección y distancia de la cámara en tercera persona con respecto al punto de mira.
        Vector3 direccionCamara = rotacionOrbita * new Vector3(0, 0, -distanciaTercera);

        // Suma de vectores
        Vector3 pos3raIdeal = puntoDeMira + direccionCamara;
        Vector3 pos3raReal = pos3raIdeal;

        // NORMALIZACIÓN (Tema: vector unitario)
        RaycastHit hit; // Estructura que almacena información sobre el resultado de un raycast, como la posición del impacto, la normal de la superficie impactada, etc.
        if (Physics.SphereCast(puntoDeMira, radioColision, direccionCamara.normalized, out hit, distanciaTercera, capaObstaculos))
        {
            // Uso de magnitud (Tema: norma del vector)
            //Saca la magnitud del vector direcciónCamara para determinar la distancia real a la que se encuentra el obstáculo detectado por el SphereCast.
            pos3raReal = puntoDeMira + direccionCamara.normalized * hit.distance;
        }

        // RESTA DE VECTORES (Tema: dirección entre puntos)
        Vector3 direccionAlJugador = puntoDeMira - pos3raReal;

        if (direccionAlJugador == Vector3.zero)
            direccionAlJugador = transform.forward;

        // Orientación basada en dirección (Tema: vector dirección)
        Quaternion rot3ra = Quaternion.LookRotation(direccionAlJugador);

        // INTERPOLACIÓN LINEAL (Tema: combinación convexa de vectores)
        transform.position = Vector3.Lerp(pos1ra, pos3raReal, transicion);

        // INTERPOLACIÓN ESFÉRICA (Tema: interpolación angular en ℝ³)
        transform.rotation = Quaternion.Slerp(rot1ra, rot3ra, transicion);
    }
}