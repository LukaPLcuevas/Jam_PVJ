using UnityEngine;

public class ManchaInteract : MonoBehaviour
{
    private bool limpiando = false;

    private float tenpo;

    public float dureza;
    
    public MissionList listObjectives;
    
    
    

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
        if (listObjectives != null) listObjectives.UpdateUI("Mancha");
    }

    public void DesactivarObjeto()
    {
        limpiando = false;
        tenpo = 0;
    }
}
