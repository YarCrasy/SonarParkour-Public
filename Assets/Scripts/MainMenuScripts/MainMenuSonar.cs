using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MainMenuSonar : MonoBehaviour
{
    const int MAX_WAVES = 8;

    [Header("References")]
    [SerializeField] Image sonarImage;

    Material mat;

    [Header("Wave Settings")]
    [SerializeField] float speed = 1.2f;
    [SerializeField] float maxRadius = 1.5f;
    [SerializeField] float thickness = 0.02f;
    [SerializeField] Color overlayColor = Color.black;

    [Header("Spawn Settings")]
    [SerializeField, Range(1, 3)] int wavesPerClick = 3;
    [SerializeField] float waveDelay = 0.15f;

    struct Wave
    {
        public Vector2 center;
        public float radius;
        public bool active;
    }

    readonly Wave[] waves = new Wave[MAX_WAVES];

    readonly Vector4[] centers = new Vector4[MAX_WAVES];
    readonly Vector4[] radii = new Vector4[MAX_WAVES];

    RectTransform rt;

    void Start()
    {
        rt = sonarImage.rectTransform;
        mat = sonarImage.material;

        Vector2 size = rt.rect.size;
        mat.SetVector("_RectSize", new Vector4(size.x, size.y, 0, 0));

        mat.SetFloat("_Thickness", thickness);
        mat.SetFloat("_MaxRadius", maxRadius);
        mat.SetColor("_Color", overlayColor);
    }

    void Update()
    {
        HandleInput();
        UpdateWaves();
    }

    void HandleInput()
    {
        if (Pointer.current == null) return;
        if (!Pointer.current.press.wasPressedThisFrame) return;

        Vector2 pos = Pointer.current.position.ReadValue();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rt,
            pos,
            null,
            out Vector2 local
        );

        Vector2 size = rt.rect.size;

        Vector2 uv = new(
            (local.x + size.x * 0.5f) / size.x,
            (local.y + size.y * 0.5f) / size.y
        );

        SpawnWaves(uv);
    }

    void SpawnWaves(Vector2 center)
    {
        int spawned = 0;

        for (int i = 0; i < MAX_WAVES && spawned < wavesPerClick; i++)
        {
            if (!waves[i].active)
            {
                waves[i].active = true;
                waves[i].center = center;
                waves[i].radius = -waveDelay * spawned;
                spawned++;
            }
        }
    }

    void UpdateWaves()
    {
        for (int i = 0; i < MAX_WAVES; i++)
        {
            if (!waves[i].active)
            {
                centers[i] = Vector4.zero;
                radii[i] = Vector4.zero;
                continue;
            }

            waves[i].radius += Time.deltaTime * speed;

            if (waves[i].radius >= maxRadius)
            {
                waves[i].active = false;
                centers[i] = Vector4.zero;
                radii[i] = Vector4.zero;
                continue;
            }

            centers[i] = new Vector4(
                waves[i].center.x,
                waves[i].center.y,
                0,
                0
            );

            radii[i] = new Vector4(
                Mathf.Max(waves[i].radius, 0),
                0,
                0,
                0
            );
        }

        mat.SetVectorArray("_Centers", centers);
        mat.SetVectorArray("_Radii", radii);
    }

    public void EmitWave(Vector3 worldPos)
    {
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, worldPos);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rt,
            screen,
            null,
            out Vector2 local
        );

        Vector2 size = rt.rect.size;

        Vector2 uv = new(
            (local.x + size.x * 0.5f) / size.x,
            (local.y + size.y * 0.5f) / size.y
        );

        SpawnWaves(uv);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (sonarImage == null) return;

        mat = sonarImage.material;
        if (mat == null) return;

        RectTransform rt = sonarImage.rectTransform;
        Vector2 size = rt.rect.size;

        mat.SetVector("_RectSize", new Vector4(size.x, size.y, 0, 0));
        mat.SetFloat("_Thickness", thickness);
        mat.SetFloat("_MaxRadius", maxRadius);
        mat.SetColor("_Color", overlayColor);
    }
#endif
}
