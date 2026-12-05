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

        if (inspectSystem.isInspecting) return;

        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distance, repairMask)) return;

        RepairingSystem repair = hit.collider.GetComponentInParent<RepairingSystem>();
        
        if (repair == null) return;

        if (repair.counted) return;
        
        inspectSystem.Inspect(repair.transform);
    }
}