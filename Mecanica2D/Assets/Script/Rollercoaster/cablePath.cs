using UnityEngine;

public class cablePath : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform[] points;
    [SerializeField] private LineRenderer line;

    private float[] acumulativeLenght;
    private Vector3[] positions;
    public float TotalLength { get; private set; }

    private void Awake()
    {
        BuildPath();
    }

    private void BuildPath()
    {
        positions = new Vector3[points.Length];
        acumulativeLenght = new float[points.Length];

        TotalLength = 0f;

        for (int pointPosition = 0; pointPosition < points.Length; pointPosition++)
        {
            positions[pointPosition] = points[pointPosition].position;

            if (pointPosition > 0)
            {
                TotalLength += Vector3.Distance(positions[pointPosition - 1], positions[pointPosition]);
            }

            acumulativeLenght[pointPosition] = TotalLength;
        }

        if (line != null)
        {
            line.useWorldSpace = true;
            line.positionCount = positions.Length;
            line.SetPositions(positions);
        }
    }

    public Vector3 GetPosition(float distance) //permite hacer movimiento entre el carrito y el siguiente punto con interpolación
    {
        int segment = FindSegment(distance);
        float length = acumulativeLenght[segment + 1] - acumulativeLenght[segment];

        float advancePercentage;
        if (length > 0.0001f)
        {
            advancePercentage = (Mathf.Clamp(distance, 0, TotalLength) - acumulativeLenght[segment]) / length; //calculamos cuanto a avanzado el corrito
        }
        else
        {
            advancePercentage = 0f;
        }

        return Vector3.Lerp(positions[segment], positions[segment + 1], advancePercentage);
    }

    public Vector3 GetTangent(float distance) //obtenemos la inclinación de 2 puntos
    {
        int segment = FindSegment(distance);

        return (positions[segment + 1] - positions[segment]).normalized;
    }

    private int FindSegment(float distance) //Ayuda a conocer donde se encuentra el ferri en ese mismo momento
    {
        distance = Mathf.Clamp(distance, 0f, TotalLength);

        for (int Length = 0; Length < acumulativeLenght.Length - 2; Length++)
        {
            if (distance < acumulativeLenght[Length + 1])
            {
                return Length;
            }
        }

        return acumulativeLenght.Length - 2;
    }

    private void OnDrawGizmos()
    {
        if (points.Length < 2) return;

        Gizmos.color = Color.yellow;

        for (int pointPosition = 0; pointPosition < points.Length; pointPosition++)
        {
            if (points[pointPosition] == null)
            {
                continue;
            }

            Gizmos.DrawSphere(points[pointPosition].position, 0.15f);

            if (pointPosition > 0 && points[pointPosition - 1] != null)
            {
                Gizmos.DrawLine(points[pointPosition - 1].position, points[pointPosition].position);
            }
        }
    }
}
