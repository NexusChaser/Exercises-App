using UnityEngine;

[CreateAssetMenu(fileName = "JumpingJackData", menuName = "ScriptableObjects/JumpingJackData", order = 1)]
public class JumpingJackData : ScriptableObject
{
    // Contador público para ver en el inspector
    [SerializeField] private int correctReps = 0;

    // Umbrales de detección (ajustables según necesidad)
    [SerializeField] private float jumpThreshold = 1.5f;        // Sensibilidad de salto
    [SerializeField] private float armSwingThreshold = 120f;    // Sensibilidad movimiento brazos
    [SerializeField] private float syncWindow = 0.3f;           // Tolerancia sincronización brazos/piernas

    public float JumpThreshold
    {
        get
        {
            return jumpThreshold;
        }
        set
        {
            jumpThreshold = value;
        }
    }

    public float ArmSwingThreshold
    {
        get
        {
            return armSwingThreshold;
        }
        set
        {
            armSwingThreshold = value;
        }
    }

    public float SyncWindow
    {
        get
        {
            return syncWindow;
        }
        set
        {
            syncWindow = value;
        }
    }
    public int CorrectReps
    {
        get
        {
            return correctReps;
        }
    }

    public void AddCorrectReps(int count)
    {
        correctReps = correctReps + count;
    }

    public void ResetCounter()
    {
        correctReps = 0;
    }
}