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

        if (Player != null) rotacionY = Player.eulerAngles.y;
        transicion = esPrimeraPersona ? 0f : 1f;
    }

    void Update()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0) esPrimeraPersona = true;
        if (Input.GetAxis("Mouse ScrollWheel") < 0) esPrimeraPersona = false;
    }

    void LateUpdate()
    {
        if (Player == null || posPrimer == null) return;

        // INTERPOLACIÓN LINEAL (Tema: combinación lineal de vectores)
        transicion = Mathf.Lerp(transicion, esPrimeraPersona ? 0f : 1f, 10f * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * sensibilidad * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidad * Time.deltaTime;

        rotacionX -= mouseY;
        rotacionY += mouseX;

        rotacionX = Mathf.Clamp(rotacionX, -45f, 60f);

        // -------- PRIMERA PERSONA --------
        // Representación vectorial en ℝ³ (Tema: Vector en el espacio tridimensional)
        Vector3 pos1ra = posPrimer.position;

        // Transformación de rotación en ℝ³ (Tema: Transformaciones vectoriales)
        Quaternion rot1ra = Quaternion.Euler(rotacionX, rotacionY, 0f);

        if (transicion < 0.5f)
        {
            Player.rotation = Quaternion.Euler(0f, rotacionY, 0f);
        }

        // -------- TERCERA PERSONA --------

        Quaternion rotacionOrbita = Quaternion.Euler(rotacionX, rotacionY, 0);

        // Suma de vectores (Tema: suma vectorial)
        Vector3 puntoDeMira = Player.position + Vector3.up * alturaTercera;

        // Multiplicación escalar de vector (Tema: producto escalar por un escalar)
        Vector3 direccionCamara = rotacionOrbita * new Vector3(0, 0, -distanciaTercera);

        // Suma de vectores
        Vector3 pos3raIdeal = puntoDeMira + direccionCamara;
        Vector3 pos3raReal = pos3raIdeal;

        // NORMALIZACIÓN (Tema: vector unitario)
        RaycastHit hit;
        if (Physics.SphereCast(puntoDeMira, radioColision, direccionCamara.normalized, out hit, distanciaTercera, capaObstaculos))
        {
            // Uso de magnitud (Tema: norma del vector)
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