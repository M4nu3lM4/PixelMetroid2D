using System.Collections;
using UnityEngine;

public class TrampaTemporizada : MonoBehaviour
{

    [Header("Tiempo Trampa")]
    [SerializeField] private float segundosActiva = 2f;

    [SerializeField] private float segundosOculta = 2f;
    [SerializeField] private float retraso = 1f;

    private Renderer renderTrampa;

    private Collider2D colisionador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        colisionador = GetComponent<Collider2D>();
        renderTrampa = GetComponent<Renderer>();

        StartCoroutine(ActivaDesactivaTrampa());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator ActivaDesactivaTrampa()
    {
        yield return new WaitForSeconds(retraso);

        while (true)
        {
            renderTrampa.enabled = true;
            colisionador.enabled = true;
            yield return new WaitForSeconds(segundosActiva);

            renderTrampa.enabled = false;
            colisionador.enabled = false;
            yield return new WaitForSeconds(segundosOculta);
        }
        

    }

    private void OnCollisionEnter2D(Collision2D colision)
    {
        if (!colision.gameObject.CompareTag("Player")) return;

        if (colision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            //Si los pies del jugador estan encima del enemigo, lo ha aplastado
            
             
                //Esta parte es para por si choca con el enemigo de forma lateral
                jugador.QuitarVidas();
            
        }

    }
}
