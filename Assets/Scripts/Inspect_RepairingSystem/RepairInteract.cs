using UnityEngine;
using UnityEngine.InputSystem;

public class RepairInteract : MonoBehaviour
{
    [SerializeField] InspectSystem inspectSystem;
    [SerializeField] LayerMask repairMask; 
    [SerializeField] float distance = 1.5f;

    void Start()
    {
        if (inspectSystem == null) inspectSystem = GetComponent<InspectSystem>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        if (inspectSystem.isInspecting)
        {
            Debug.Log("isInspecting ya está en true");
            return;
        }

        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distance, repairMask))
        {
            Debug.Log("El rayo no golpea nada en la layer Repairable");
            return;
        }

        RepairingSystem repair = hit.collider.GetComponentInParent<RepairingSystem>();
        if (repair == null)
        {
            Debug.Log($"golpeé {hit.collider.name} pero no tiene RepairingSystem");
            return;
        }

        // Ya reparado: no se vuelve a abrir.
        if (repair.counted)
        {
            Debug.Log($"{repair.name} ya está reparado");
            
            return;
        }

        Debug.Log($"Entrando a {repair.name}");
        inspectSystem.Inspect(repair.transform);
    }
}