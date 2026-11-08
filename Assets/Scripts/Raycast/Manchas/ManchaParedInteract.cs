using UnityEngine;

public class ManchaParedInteract : MonoBehaviour
{
    private bool limpiando = false;

    private float tenpo;

    public float dureza;
  
    public float velocidadRotacion = 5f;
    private bool debeCentrar = false;
    private Transform camaraPrincipal;
    
    
    void Start()
    {
        // Buscamos la cámara principal automáticamente al iniciar
        camaraPrincipal = Camera.main.transform;
    }

    public void ActivarObjeto()
    {
        ActivarCentrado();
       
        if (!limpiando)
        {
            tenpo += Time.deltaTime;
            
            if (tenpo >= dureza)
            {
                limpiando = true;
                EjecutarAccion();
            }
        }
    }

    public void EjecutarAccion()
    {
        DesactivarCentrado();
       
        Destroy(gameObject);
    }

    public void DesactivarObjeto()
    {
        DesactivarCentrado();
        limpiando = false;
        tenpo = 0;
    }

    public void CentrarVista()
    {
        if (debeCentrar && camaraPrincipal != null)
        {
            Vector3 direccion = transform.position - camaraPrincipal.position;
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            
            camaraPrincipal.rotation = Quaternion.Slerp(camaraPrincipal.rotation, rotacionObjetivo, velocidadRotacion * Time.deltaTime);
        }
    }
    public void ActivarCentrado()
    {
        debeCentrar = true;
    }

    // Método para detenerlo si el jugador cierra el menú
    public void DesactivarCentrado()
    {
        debeCentrar = false;
    }
}

