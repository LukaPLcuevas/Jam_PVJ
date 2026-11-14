using UnityEngine;
using UnityEngine.InputSystem;

public class RepairingSystem : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Renderer targetRenderer;

    [Header("Textures")] 
    [SerializeField] Texture DamagedTexture;
    [SerializeField] Texture FixedTexture;

    [Header("BrushSettings")] [SerializeField]
    int resolution = 256;

    [SerializeField] int brushRadius = 32;

    // ---------------------------- SHADER ----------------------------
    // "readonly" asigna el valor una vez y no se puede modificar.
    // "int" porque unity reconoce las propiedades el shader como un número.
    static readonly int DamagedId = Shader.PropertyToID("_DamagedTexture");
    static readonly int FixedId = Shader.PropertyToID("_FixedTexture");
    static readonly int MaskId = Shader.PropertyToID("_Mask");

    Texture2D damageMask;
    Material mat;
    [SerializeField] bool isActive;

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
        // 255 "g" = máscara visible. El objeto se debe ver roto.
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 255, 0, 255);
        damageMask.SetPixels32(pixels);
        damageMask.Apply();

        mat.SetTexture(MaskId, damageMask);
    }

    public void SetActive(bool value) => isActive = value;

    void Update()
    {
        if (!isActive) return;

        var mouse = Mouse.current;
        if (mouse == null || damageMask == null) return;
        if (!mouse.leftButton.isPressed) return;

        // La cámara lanza un rayo hacia la posición del mouse.
        Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        // Punto golpeado => píxeles.
        Vector2 uv = hit.textureCoord;
        
        // Punto central del pincel en píxeles.
        int cx = (int)(uv.x * damageMask.width);
        int cy = (int)(uv.y * damageMask.height);

        // Recorro el cuadrado que rodea al centro
        for (int offsetX = -brushRadius; offsetX <= brushRadius; offsetX++)
        {
            for (int offsetY = -brushRadius; offsetY <= brushRadius; offsetY++)
            {
                int pixelX = cx + offsetX;
                int pixelY = cy + offsetY;
                if (pixelX < 0 || pixelX >= damageMask.width || pixelY < 0 || pixelY >= damageMask.height) continue;
                damageMask.SetPixel(pixelX, pixelY, new Color(0, 0, 0, 1));
            }
        }
        
        damageMask.Apply();
    }
    
}