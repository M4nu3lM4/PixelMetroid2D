using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;
using MinAttribute = UnityEngine.MinAttribute;
public class PlataformasIntermitentes : MonoBehaviour
{
    [Header("SegundosAtiva")]

    //Tiempo que será visible la plataforma
    [SerializeField] private float tiempoVisible = 2f;
    //Tiempo que estará oculta
    [SerializeField] private float tiempoOculta= 2f;
    [SerializeField] private float retraso = 0f;

    //declaramos los dos compoennetes relacionados con la icolisión de la plataforma
    private Renderer renderPlat;
    private TilemapCollider2D collider2DPlat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider2DPlat = GetComponent<TilemapCollider2D>();
        renderPlat = GetComponent<Renderer>();

        StartCoroutine(cicloPlataforma());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //Esto es una courtine para implementarla he mirado en la documentaciñon de unity
    IEnumerator cicloPlataforma()
    {
        //Es opcional por si hacemos secuencia de tiempo
        yield return new WaitForSeconds(retraso);

        while (true)
        {
            renderPlat.enabled = true;
            collider2DPlat.enabled = true;
            yield return new WaitForSeconds(tiempoVisible);

            renderPlat.enabled = false;
            collider2DPlat.enabled = false;

            yield return new WaitForSeconds(tiempoOculta);

        }
    }
}
