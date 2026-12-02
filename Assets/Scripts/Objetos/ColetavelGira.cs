using UnityEngine;

public class ColetavelGira : MonoBehaviour
    
{
    public float velocidaDogiro = 90f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }

    }
    private void Update()
    {
        transform.Rotate(0, velocidaDogiro * Time.deltaTime, 0);
    }
}