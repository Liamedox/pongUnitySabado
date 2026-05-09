using UnityEngine;

public class bola : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField]
    private float Speed = 8f;

    [SerializeField]
    private float increaseSpeed = 0.5f;

    [SerializeField]
    private float maxSpeed = 20f;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //lançar a bola em uma direçao aleatoria
        float x = Random.value > 0.5f ? -1 : 1;
        float y = Random.Range(-0.5f, 0.5f);

        rb.linearVelocity = new Vector2(x, y).normalized * Speed;

    }

    private void FixedUpdate()
    {
        //rb.linearVelocity = rb.linearVelocity.normalized * Speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("player") || collision.gameObject.CompareTag("enemy"))
        {

            Speed += increaseSpeed;//Aumentar velocidade

            if (Speed > maxSpeed)// Limitar a velocidade
            {
                Speed = maxSpeed;
            }
            //Descobrir o ponto de contato
            float impactoY = transform.position.y - collision.transform.position.y;
            //Definir a direçao onde ela vai ser impulsionada
            float directionX = collision.gameObject.CompareTag("player") ? -1 : 1;
            Vector2 direction = new Vector2(directionX, impactoY).normalized;
            //Aplicar a nova velocidade
            rb.linearVelocity = direction * Speed;

        }


    }












}

