using UnityEngine;

public class ArmaToFlama : MonoBehaviour
{
    [SerializeField] private GameObject mirilla;
    private GameObject proyectil;
    private float frecuenciaDeDisparo;

    private float tiempoDeEspera;

    public void Disparar()
    {
        tiempoDeEspera -= Time.deltaTime;

        if (tiempoDeEspera <= 0)
        {
            Instantiate(proyectil, mirilla.transform.position, transform.rotation);

            tiempoDeEspera = 1 / frecuenciaDeDisparo;

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobar si estamos colisionando con un tanque.
        if (collision.gameObject.GetComponentInParent<TankLife>() == null)
            return;
        
        if (transform.parent != null)
            return;

        DisparadorDeArmas componente = collision.gameObject.GetComponentInParent<DisparadorDeArmas>();
        // Comprobar si ese tanque puede recoger el arma.
        GameObject slotDeArma = componente.ConseguirSlotDeArmaVacio();
        if (slotDeArma == null)
            return;

        AcoplarASlotDeArma(slotDeArma, componente);
    }

    // Se llama cuando colisionamos con un arma que este en el suelo.
    public void AcoplarASlotDeArma(GameObject slotDeArma, DisparadorDeArmas componente)
    {
        // Pegar el arma al tanque.
        GameObject arma = gameObject;
        arma.transform.SetParent(slotDeArma.transform);

        arma.transform.position = slotDeArma.transform.position;
        arma.transform.rotation = slotDeArma.transform.rotation;

        // Conectar el arma a los sistemas de disparo.
        componente.alotFlamingWeapons.Add(this);

        // Incrementar la vida de nuestro tanque.
        // Y activar las colisiones del arma y su vida.
    }

    public static GameObject Spawnear(TipoDeArma tipoDeArma, Vector3 position, Quaternion rotation)
    {
        // Spawnear
        GameObject arma = Instantiate(tipoDeArma.arma, position, Quaternion.identity);

        // Copiamos la información del TipoDeArma -> ArmaToFlama
        ArmaToFlama armaFlama = arma.GetComponent<ArmaToFlama>();
        armaFlama.frecuenciaDeDisparo = tipoDeArma.frecuenciaDeDisparo;
        armaFlama.proyectil = tipoDeArma.balas;

        return arma;
    }

    // Funcion de collision. => Quitar vida del arma y del tanque.

    // Destruir el arma.
}