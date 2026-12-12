using Unity.VisualScripting;
using UnityEngine;

public class LLave : MonoBehaviour
{
    [UnitHeaderInspectable("Puerta")]

    [SerializeField] private Puerta puertaQueAbre;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if(puertaQueAbre != null)
        {
            puertaQueAbre.Abrir();
        }
        else
        {
            Debug.LogError("Asigna la puerta que abre esta llave",this);
        }
        Destroy(gameObject); 
    }
}
