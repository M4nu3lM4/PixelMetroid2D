using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlataformasDerrumban : MonoBehaviour
{

    [Header("SegundosCaida")]

    //Tiempo de caida de la plataforma
    [SerializeField] private float tiempoEspera = 1f;

    //Velocidad de caida
    [SerializeField] private float velocidadCaida = 3f;

    private Rigidbody2D rb;

    //Utilizo un boolean para saber si el jugador está en la plataforma llamado estaEnPlataforma

    private bool jugadorEstaEnPlataforma = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            jugadorEstaEnPlataforma = true;
        }
    }


}
