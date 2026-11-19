using UnityEngine;
using UnityEngine.InputSystem;

public class RepairingSystem : MonoBehaviour
{
    [SerializeField] bool isActive;
    [SerializeField] Camera cam;
    [SerializeField] Renderer targetRenderer;

    [Header("Textures")] 
    [SerializeField] Texture DamagedTexture;
    [SerializeField] Texture FixedTexture;

    [Header("Brush Settings")] [SerializeField]
    int resolution = 256;
    [SerializeField] private float screenBrushRadius = 40f;
    [SerializeField] int maxBrushRadius = 128;
    
    public string missionKey = "Repairable";
    public bool counted;
    [SerializeField, Range(0f, 1f)] float completeAmount = 0.60f;
    int repairedCount;
    
    int currentRadius = 32;
    Texture2D ringTexture;
    bool hasHit;

    // ---------------------------- SHADER ----------------------------
    // "readonly" asigna el valor una vez y no se puede modificar.
    // "int" porque unity reconoce las propiedades el shader como un número.
    static readonly int DamagedId = Shader.PropertyToID("_DamagedTexture");
    static readonly int FixedId = Shader.PropertyToID("_FixedTexture");
    static readonly int MaskId = Shader.PropertyToID("_Mask");
    
    Texture2D damageMask;
    Material mat;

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
            Debug.LogError($"El shader de [{name}] no tiene alguna propiedad");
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

        CreateRing();
    }

    public void SetActive(bool value) => isActive = value;
    public float GetProgress() { return (float)repairedCount / (resolution * resolution); }
    public bool IsComplete() { return GetProgress() >= completeAmount; }
    
    void Update()
    {
        if (!isActive) return;

        var mouse = Mouse.current;
        if (mouse == null || damageMask == null) return;
        
        Vector2 mousePos = mouse.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        hasHit = Physics.Raycast(ray, out RaycastHit hit);

        // Si golpeé y NO es este objeto ni un hijo, lo ignoro.
        if (hasHit && !hit.collider.transform.IsChildOf(transform))
        {
            hasHit = false;
        }

        if (hasHit)
        {
            Ray ray2 = cam.ScreenPointToRay(mousePos + Vector2.right * 10f);
            if (Physics.Raycast(ray2, out RaycastHit hit2) && hit2.collider == hit.collider)
            {
                float texPixelsPerScreenPixel = (hit2.textureCoord - hit.textureCoord).magnitude * damageMask.width / 10f;

                if (texPixelsPerScreenPixel > 0.0001f)
                {
                    int radius = Mathf.RoundToInt(screenBrushRadius * texPixelsPerScreenPixel);
                    currentRadius = Mathf.Clamp(radius, 15, maxBrushRadius);
                }
            }
        }
        
        if (!mouse.leftButton.isPressed) return;
        if (!hasHit) return;
        
        // Punto golpeado => píxeles
        Vector2 uv = hit.textureCoord;
        int cx = (int)(uv.x * damageMask.width);
        int cy = (int)(uv.y * damageMask.height);
        
        for (int dx = -currentRadius; dx <= currentRadius; dx++)
        {
            for (int dy = -currentRadius; dy <= currentRadius; dy++)
            {
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > currentRadius) continue;

                int px = cx + dx;
                int py = cy + dy;
                if (px < 0 || px >= damageMask.width || py < 0 || py >= damageMask.height) continue;

                float repair = 1f - dist / currentRadius;
                float oldDamage = damageMask.GetPixel(px, py).g;
                float damage = Mathf.Min(oldDamage, 1f - repair);

                damageMask.SetPixel(px, py, new Color(0, damage, 0, 1));
            }
        }

        damageMask.Apply();
    }

    void CreateRing()
    {
        int size = 128;
        ringTexture = new Texture2D(size, size, TextureFormat.RGBA32, false, true);
        float center = size / 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center)) / center;
                bool isRing = distance <= 1f && distance >= 0.90f;
                ringTexture.SetPixel(x, y, isRing ? Color.white : new Color(0, 0, 0, 0));
            }
        }
        
        ringTexture.Apply();
    }
    
    // Dibuja el radio del pincel en el juego.
    void OnGUI()
    {
        if (!isActive || !hasHit || ringTexture == null) return;
        
        Vector2 m = Mouse.current.position.ReadValue();
        float diameter = screenBrushRadius * 2f;
        
        GUI.DrawTexture(new Rect(m.x - screenBrushRadius, Screen.height - m.y - screenBrushRadius, diameter, diameter), ringTexture);
    }

    void OnDestroy()
    {
        if (mat != null) Destroy(mat);
        if (damageMask != null) Destroy(damageMask);
        if (ringTexture != null) Destroy(ringTexture);
    }
    
    public void FinishRepair()
    {
        var pixels = new Color32[resolution * resolution];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 0, 0, 255);
        damageMask.SetPixels32(pixels);
        damageMask.Apply();
        repairedCount = resolution * resolution;
    }
}

