using UnityEngine;

public class ManchaInteract : MonoBehaviour
{
    private bool limpiando = false;

    private float tenpo;

    public float dureza;
    
    
    

    public void ActivarObjeto()
    {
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
       
        Destroy(gameObject);
    }

    public void DesactivarObjeto()
    {
        limpiando = false;
        tenpo = 0;
    }
}
