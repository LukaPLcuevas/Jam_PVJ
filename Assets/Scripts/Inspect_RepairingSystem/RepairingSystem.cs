using UnityEngine;
using UnityEngine.InputSystem;

public class RepairingSystem : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Renderer targetRenderer;
    
    [Header("Textures")]
    [SerializeField] Texture DamagedTexture;
    [SerializeField] Texture FixedTexture;
    
    [Header("BrushSettings")]
    [SerializeField] int resolution = 256;
    [SerializeField] int brushRadius = 64;
    
    // ---------------------------- SHADER ----------------------------
    // "readonly" asigna el valor una vez y no se puede modificar.
    // "int" porque unity reconoce las propiedades el shader como un número.
    static readonly int DamagedId = Shader.PropertyToID("_DamagedTexture");
    static readonly int FixedId = Shader.PropertyToID("_FixedTexture");
    static readonly int MaskId = Shader.PropertyToID("_Mask");

    Texture2D damageMask;
    Material mat;
    bool isActive;

    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }
        
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }
        
        mat = targetRenderer.material;
        
        if (!mat.HasProperty(FixedId) || !mat.HasProperty(DamagedId) || !mat.HasProperty(MaskId))
        {
            Debug.LogError($"[{name}] El shader no tiene alguna propiedad");
            return;
        }
        
        mat.SetTexture(DamagedId, DamagedTexture);
        mat.SetTexture(FixedId, FixedTexture);
        
        damageMask = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
        damageMask.wrapMode = TextureWrapMode.Clamp;
        damageMask.filterMode = FilterMode.Bilinear;
        
        var pixels = new Color32[resolution * resolution];
        // 255 "g" = máscara visible. El objeto se ve roto.
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 255, 0, 255);
        damageMask.SetPixels32(pixels);
        damageMask.Apply();

        mat.SetTexture(MaskId, damageMask);
    }
    
    public void SetActive(bool value) => isActive = value;
    
    /*void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || damageMask == null) return;
        if (!mouse.leftButton.isPressed) return;

        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        Vector2 uv = hit.textureCoord;
        int cx = (int)(uv.x * damageMask.width);
        int cy = (int)(uv.y * damageMask.height);

        for (int dx = -brushRadius; dx <= brushRadius; dx++)
        {
            for (int dy = -brushRadius; dy <= brushRadius; dy++)
            {
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > brushRadius) continue;

                int px = cx + dx;
                int py = cy + dy;
                if (px < 0 || px >= damageMask.width || py < 0 || py >= damageMask.height) continue;

                float repair = 1f - dist / brushRadius;
                float damage = damageMask.GetPixel(px, py).g;
                damage = Mathf.Min(damage, 1f - repair);

                damageMask.SetPixel(px, py, new Color(0, damage, 0, 1));
            }
        }

        damageMask.Apply();
    }*/
}