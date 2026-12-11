using UnityEngine;

public class VerticalPlatform : MonoBehaviour
{
    [Header("Limites Verticais")]
    public float minY;
    public float maxY;

    [Header("Movimento")]
    public float speed = 2f;

    private bool goingUp = true;

    void Start()
    {
        // Garante que os limites estejam corretos.
        if (minY > maxY)
        {
            float temp = minY;
            minY = maxY;
            maxY = temp;
        }

        // Decide a direção inicial com base na posição atual.
        if (transform.position.y >= maxY)
        {
            goingUp = false;
        }
        else
        {
            goingUp = true;
        }
    }

    void Update()
    {
        float currentY = transform.position.y;

        if (goingUp)
        {
            currentY = Mathf.MoveTowards(
                currentY,
                maxY,
                speed * Time.deltaTime
            );

            transform.position = new Vector3(
                transform.position.x,
                currentY,
                transform.position.z
            );

            if (Mathf.Approximately(currentY, maxY))
            {
                goingUp = false;
            }
        }
        else
        {
            currentY = Mathf.MoveTowards(
                currentY,
                minY,
                speed * Time.deltaTime
            );

            transform.position = new Vector3(
                transform.position.x,
                currentY,
                transform.position.z
            );

            if (Mathf.Approximately(currentY, minY))
            {
                goingUp = true;
            }
        }
    }
}