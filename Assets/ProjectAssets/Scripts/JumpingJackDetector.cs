using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class JumpingJackDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text counter;
    [SerializeField] private JumpingJackData jumpingJackData;

    // Variables de estado
    private bool armsUp = false;
    private bool jumped = false;
    private float lastJumpTime = 0f;
    private Vector3 initialGravity;

    // Filtro para datos del sensor
    private const float filterFactor = 0.1f;
    private Vector3 filteredAccel;

    // Historial de rotaciones
    private Queue<Quaternion> rotationHistory = new Queue<Quaternion>();
    private const int historySize = 10;

    void Start()
    {
        // Habilitar sensores
        Input.gyro.enabled = true;
        initialGravity = Input.gyro.gravity.normalized;
    }

    void Update()
    {
        // 1. Filtrar datos del acelerómetro
        filteredAccel = Vector3.Lerp(filteredAccel, Input.acceleration, filterFactor);

        // 2. Detectar salto vertical (pico de aceleración)
        float verticalAccel = Vector3.Dot(filteredAccel, Vector3.up);
        if (verticalAccel > jumpingJackData.JumpThreshold && !jumped)
        {
            jumped = true;
            lastJumpTime = Time.time;
        }

        // 3. Analizar movimiento de brazos con giroscopio
        Quaternion currentRotation = Input.gyro.attitude;
        rotationHistory.Enqueue(currentRotation);
        if (rotationHistory.Count > historySize) rotationHistory.Dequeue();

        float armMovement = CalculateArmMovement();

        // 4. Detectar posición de brazos
        if (armMovement > jumpingJackData.ArmSwingThreshold && !armsUp)
        {
            armsUp = true;
        }
        else if (armMovement < jumpingJackData.ArmSwingThreshold / 2 && armsUp)
        {
            armsUp = false;

            // 5. Validar sincronización con salto
            if (jumped && (Time.time - lastJumpTime) < jumpingJackData.SyncWindow)
            {
                jumpingJackData.AddCorrectReps(1);
                counter.text = jumpingJackData.CorrectReps.ToString();
                Debug.Log($"Repetición correcta! Total: {jumpingJackData.CorrectReps}");
            }

            jumped = false;
        }
    }

    private float CalculateArmMovement()
    {
        // Calcular rango de rotación en ventana de tiempo
        if (rotationHistory.Count < 2) return 0f;

        Quaternion first = rotationHistory.Peek();
        Quaternion last = rotationHistory.ToArray()[rotationHistory.Count - 1];

        // Calcular diferencia angular
        return Quaternion.Angle(first, last);
    }
}
