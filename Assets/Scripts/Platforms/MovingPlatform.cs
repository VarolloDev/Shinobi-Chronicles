using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Pontos de Movimento")]
    public Vector3 pointA;
    public Vector3 pointB;

    [Header("Movimento")]
    public float speed = 2f;

    private Vector3 target;

    void Start()
    {
        // Começa no ponto A.
        transform.position = pointA;

        // Primeiro destino será o ponto B.
        target = pointB;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        // Chegou ao destino.
        if (transform.position == target)
        {
            if (target == pointB)
            {
                target = pointA;
            }
            else
            {
                target = pointB;
            }
        }
    }
}