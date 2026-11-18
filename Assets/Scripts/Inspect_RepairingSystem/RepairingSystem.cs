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

    [Header("Brush Settings")]
    [SerializeField] int resolution = 256;
    [SerializeField] float screenBrushRadius = 40f;
    [SerializeField] int maxBrushRadius = 128;

    [Header("Progreso")]
    [SerializeField, Range(0f, 1f)] float completeAmount = 0.85f;  // cuánto hay que reparar para darlo por listo
    public string missionKey = "Repair";   // debe coincidir con el "Tag Objec" de la misión
    public bool counted;                   // ya se sumó a la lista (para no sumarlo dos veces)

    // ---------------------------- SHADER ----------------------------
    static readonly int DamagedId = Shader.PropertyToID("_DamagedTexture");
    static readonly int FixedId = Shader.PropertyToID("_FixedTexture");
    static readonly int MaskId = Shader.PropertyToID("_Mask");

    // Daño (canal G, 0-255) por debajo de este valor cuenta como "reparado"
    const byte RepairedThreshold = 80;

    Texture2D damageMask;
    Color32[] maskPixels;      // copia de la máscara en memoria: se edita aquí y se sube de una vez
    int repairedCount;         // cuántos píxeles ya están reparados
    Material mat;

    int currentRadius = 32;
    Texture2D ringTexture;
    bool hasHit;
    int activatedFrame = -1;

    void Start()
    {
        if (cam == null) cam = Camera.main;
        if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();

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

        // 255 en "g" = daño total. El objeto se ve roto.
        maskPixels = new Color32[resolution * resolution];
        for (int i = 0; i < maskPixels.Length; i++) maskPixels[i] = new Color32(0, 255, 0, 255);
        damageMask.SetPixels32(maskPixels);
        damageMask.Apply();

        mat.SetTexture(MaskId, damageMask);

        CreateRing();
    }

    public void SetActive(bool value)
    {
        isActive = value;
        if (value) activatedFrame = Time.frameCount;   // para ignorar el clic que abrió la inspección
    }

    public float GetProgress()
    {
        if (maskPixels == null) return 0f;
        return (float)repairedCount / maskPixels.Length;
    }

    public bool IsComplete()
    {
        return GetProgress() >= completeAmount;
    }

    // Deja el objeto 100% reparado (lo que falte por pintar)
    public void FinishRepair()
    {
        if (damageMask == null) return;

        for (int i = 0; i < maskPixels.Length; i++) maskPixels[i] = new Color32(0, 0, 0, 255);
        repairedCount = maskPixels.Length;

        damageMask.SetPixels32(maskPixels);
        damageMask.Apply();
    }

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
            // Segundo rayo 10 px a la derecha: así sé cuántos píxeles de textura equivalen a 1 de pantalla
            Ray ray2 = cam.ScreenPointToRay(mousePos + Vector2.right * 10f);
            if (Physics.Raycast(ray2, out RaycastHit hit2) && hit2.collider == hit.collider)
            {
                float texPixelsPerScreenPixel = (hit2.textureCoord - hit.textureCoord).magnitude * resolution / 10f;

                if (texPixelsPerScreenPixel > 0.0001f)
                {
                    int radius = Mathf.RoundToInt(screenBrushRadius * texPixelsPerScreenPixel);
                    currentRadius = Mathf.Clamp(radius, 1, maxBrushRadius);
                }
            }
        }

        if (!mouse.leftButton.isPressed) return;
        if (!hasHit) return;
        if (Time.frameCount == activatedFrame) return;   // ignora el clic que abrió la inspección

        Paint(hit.textureCoord);
    }

    void Paint(Vector2 uv)
    {
        int cx = (int)(uv.x * resolution);
        int cy = (int)(uv.y * resolution);
        int r = currentRadius;
        int radiusSqr = r * r;

        // Recorro solo el cuadrado del pincel, recortado a los bordes de la textura
        int minX = Mathf.Max(cx - r, 0);
        int maxX = Mathf.Min(cx + r, resolution - 1);
        int minY = Mathf.Max(cy - r, 0);
        int maxY = Mathf.Min(cy + r, resolution - 1);

        bool changed = false;

        for (int py = minY; py <= maxY; py++)
        {
            for (int px = minX; px <= maxX; px++)
            {
                int dx = px - cx;
                int dy = py - cy;
                int distSqr = dx * dx + dy * dy;
                if (distSqr > radiusSqr) continue;   // fuera del círculo (sin calcular raíz)

                // Centro = daño 0, borde = daño 255
                float repair = 1f - Mathf.Sqrt(distSqr) / r;
                byte newDamage = (byte)Mathf.RoundToInt((1f - repair) * 255f);

                int index = py * resolution + px;
                byte oldDamage = maskPixels[index].g;

                // El daño solo puede bajar, nunca subir
                if (newDamage >= oldDamage) continue;

                maskPixels[index] = new Color32(0, newDamage, 0, 255);
                changed = true;

                // Cuento el píxel como reparado justo cuando cruza el umbral
                if (oldDamage >= RepairedThreshold && newDamage < RepairedThreshold) repairedCount++;
            }
        }

        // Subo la textura a la GPU solo si algo cambió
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

    // Dibuja el radio del pincel en el juego.
    void OnGUI()
    {
        // OnGUI corre varias veces por frame; solo dibujo en el Repaint
        if (Event.current.type != EventType.Repaint) return;
        if (!isActive || !hasHit || ringTexture == null || Mouse.current == null) return;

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
}