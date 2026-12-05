using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RepairingSystem : MonoBehaviour
{
    [SerializeField] bool isActive;
    [SerializeField] Camera cam;
    [SerializeField] Renderer targetRenderer;

    [Header("UI")]
    [SerializeField] TMP_Text progressText;

    [Header("Textures")]
    [SerializeField] Texture DamagedTexture;
    [SerializeField] Texture FixedTexture;

    [Header("Brush Settings")]
    [SerializeField] int resolution;
    [SerializeField] private float screenBrushRadius;
    [SerializeField] int maxBrushRadius;

    [Header("Completion")]
    [SerializeField, Range(0f, 1f)] float requiredPercent;
    [SerializeField, Range(0f, 1f)] float repairedLimit; 

    public string missionKey = "Repairable";
    
    public bool counted;

    int currentRadius = 32;
    Texture2D ringTexture;
    bool hasHit;

    // ---------------------------- PROGRESO ----------------------------
    float[] damageData;
    Color32[] maskPixels;
    int repairedCount;
    
    public float RepairedPercent => damageData == null ? 0f : (float)repairedCount / damageData.Length;
    public bool IsRepairedEnough => RepairedPercent >= requiredPercent;

    // ---------------------------- SHADER ----------------------------
    static readonly int DamagedId = Shader.PropertyToID("_DamagedTexture");
    static readonly int FixedId = Shader.PropertyToID("_FixedTexture");
    static readonly int MaskId = Shader.PropertyToID("_Mask");

    Texture2D damageMask;
    Material mat;

    void Start()
    {
        if (progressText != null) progressText.gameObject.SetActive(false);

        if (cam == null) cam = Camera.main;

        if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();

        mat = targetRenderer.material;

        if (!mat.HasProperty(FixedId) || !mat.HasProperty(DamagedId) || !mat.HasProperty(MaskId))
        {
            Debug.LogError($"Al shader de [{name}] le falta una propiedad");
            return;
        }

        mat.SetTexture(DamagedId, DamagedTexture);
        mat.SetTexture(FixedId, FixedTexture);

        damageMask = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false, true);
        damageMask.wrapMode = TextureWrapMode.Clamp;
        damageMask.filterMode = FilterMode.Bilinear;
        
        maskPixels = new Color32[resolution * resolution];
        for (int i = 0; i < maskPixels.Length; i++) maskPixels[i] = new Color32(0, 255, 0, 255);
        damageMask.SetPixels32(maskPixels);
        damageMask.Apply();

        damageData = new float[resolution * resolution];
        for (int i = 0; i < damageData.Length; i++) damageData[i] = 1f;
        repairedCount = 0;

        mat.SetTexture(MaskId, damageMask);

        CreateRing();
    }
    
    public void SetActive(bool value)
    {
        isActive = value;
        if (progressText != null) progressText.gameObject.SetActive(value);
    }

    void Update()
    {
        if (!isActive) return;
        
        if (progressText != null) progressText.text = $"Reparado: {RepairedPercent * 100f:0}% (mínimo {requiredPercent * 100f:0}%)";

        var mouse = Mouse.current;
        if (mouse == null || damageMask == null) return;

        Vector2 mousePos = mouse.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);
        hasHit = Physics.Raycast(ray, out RaycastHit hit);
        
        if (hasHit && !hit.collider.transform.IsChildOf(transform))
        {
            hasHit = false;
        }

        if (hasHit)
        {
            Ray ray2 = cam.ScreenPointToRay(mousePos + Vector2.right * 10f);
            if (Physics.Raycast(ray2, out RaycastHit hit2) && hit2.collider == hit.collider)
            {
                float texPixelsPerScreenPixel = (hit2.textureCoord2 - hit.textureCoord2).magnitude * damageMask.width / 10f;

                if (texPixelsPerScreenPixel > 0.0001f)
                {
                    int radius = Mathf.RoundToInt(screenBrushRadius * texPixelsPerScreenPixel);
                    currentRadius = Mathf.Clamp(radius, 15, maxBrushRadius);
                }
            }
        }

        if (!mouse.leftButton.isPressed) return;
        if (!hasHit) return;
        
        Vector2 uv = hit.textureCoord2;
        int cx = (int)(uv.x * damageMask.width);
        int cy = (int)(uv.y * damageMask.height);

        bool changed = false;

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
                int idx = py * damageMask.width + px;
                float oldDamage = damageData[idx];
                float damage = Mathf.Min(oldDamage, 1f - repair);

                if (damage < oldDamage)
                {
                    if (oldDamage > repairedLimit && damage <= repairedLimit) repairedCount++;

                    damageData[idx] = damage;
                    maskPixels[idx] = new Color32(0, (byte)(damage * 255f), 0, 255);
                    changed = true;
                }
            }
        }

        if (changed)
        {
            damageMask.SetPixels32(maskPixels);
            damageMask.Apply();
        }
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
    
    void OnGUI()
    {
        if (!isActive || !hasHit || ringTexture == null) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 m = mouse.position.ReadValue();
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
        if (damageMask == null) return;

        for (int i = 0; i < maskPixels.Length; i++) maskPixels[i] = new Color32(0, 0, 0, 255);
        damageMask.SetPixels32(maskPixels);
        damageMask.Apply();
    }
}