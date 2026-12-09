using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlataformasDerrumban : MonoBehaviour
{

    [Header("SegundosCaida")]

    //Tiempo de caida de la plataforma
    [SerializeField] private float tiempoEspera = 1f;

    //Velocidad de caida
    [SerializeField] private float velocidadCaida = 3f;

    //Atributos de la plataforma
    private Rigidbody2D rb;
    private Collider2D col;

    //Utilizo un boolean para saber si el jugador está en la plataforma llamado estaEnPlataforma

    //Bandera para la corrutina
    private bool jugadorEstaEnPlataforma = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Obtengo los componentes de la fisica rigidbody2D y el collider2D
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Con este metodo lo que hacemos es que cuando la plataforma detecte al jugador el boolean estaEnPlatafroma se vuelve true y se ejecuta la cortina
    private void OnCollisionEnter2D(Collision2D colision)
    {
        //Compruebo si la plataforma ha chocado con el objeto Player
        if (colision.gameObject.CompareTag("Player"))
        {
            jugadorEstaEnPlataforma = true; //Marco que ya ha sido pisada
            StartCoroutine(CaerDespuesDeEsperar());//Arranco la cuenta atras de la corrutina
        }
    }

    //Este metodo aplica la logica de que la plataforma caiga y desaparezca despues del tiempo de caida
    private IEnumerator CaerDespuesDeEsperar()
    {
        // Aqui pausamos el método durante los segundos indicados en tiempoEspera
        yield return new WaitForSeconds(tiempoEspera);
        if (jugadorEstaEnPlataforma)
        {

            //Descativamos el collider
            col.enabled = false;
            //le ponemos la gravedad
            rb.gravityScale = 1f;
            //Le indicamos la direccion y la velocidad calculada
            rb.linearVelocity = Vector2.down * velocidadCaida;
            //destruimos el objeto despues del tiempo de caida
            Destroy(gameObject, 2f);
        }
    }


}
