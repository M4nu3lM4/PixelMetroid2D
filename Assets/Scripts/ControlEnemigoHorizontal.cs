using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigoHorizontal : MonoBehaviour
{
    [Header("Movimiento")]

    public float velocidad = 2f;

    public Vector2 posicionFinal;

    private Vector2 posicionInicial;

    private bool movimientoHaciaArriba = true;

    [SerializeField] private float tolerancia = 0.1f;

    private SpriteRenderer renderizador;

    private Animator animador;

    private Rigidbody2D fisica;

    private Collider2D colisionador;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponent<SpriteRenderer>();
        colisionador = GetComponent<Collider2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {


        if (velocidad <= 0f)
            return;

        //if (movimientoHaciaArriba)
        //{
        //posicionObjetivo = posicionFinal;
        //}
        //else
        //{
        //posicionObjetivo = posicionInicial;
        //}

        Vector2 posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;


        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            //if (movimientoHaciaArriba)
            //{
            //movimientoHaciaArriba = false;
            //posicionObjetivo = posicionInicial;
            //}
            //else
            //{
            //movimientoHaciaArriba = true;
            //posicionObjetivo = posicionFinal;
            //}

            movimientoHaciaArriba = !movimientoHaciaArriba;
            posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;
            Debug.Log("Posicion objetivo: " + posicionObjetivo);

        }
        OrientarSprite(posicionObjetivo);

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
    }

    private void OrientarSprite(Vector2 objetivo)
    {
        if (renderizador == null) return;
        if (objetivo.x > fisica.position.x)
        {
            renderizador.flipX = true;
        }
        else if (objetivo.x < fisica.position.x)
        {
            renderizador.flipX = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player")) return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            //Si los pies del jugador estan encima del enemigo, lo ha aplastado
            if (colision.collider.bounds.min.y > colisionador.bounds.max.y - 0.2f)
            {
                jugador.RebotarJugador();
                Destroy(gameObject);
            }
            else
            {
                //Esta parte es para por si choca con el enemigo de forma lateral
                jugador.QuitarVidas();
            }
        }

    }


}