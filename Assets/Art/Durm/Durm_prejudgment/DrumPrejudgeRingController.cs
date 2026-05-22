using UnityEngine;

/// <summary>
/// Attach to a quad/plane. It drives a shrinking ring prejudge effect
/// and assigns the required runtime material automatically.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class DrumPrejudgeRingController : MonoBehaviour
{
    private const string ShaderName = "Custom/DrumPrejudgeRing";

    [Header("Renderer")]
    [SerializeField] private Renderer targetRenderer;

    [Header("Timing")]
    [SerializeField] private float preWindow = 0.6f;
    [SerializeField] private float goodWindow = 0.12f;

    [Header("Ring Shape")]
    [SerializeField] private float startRadius = 0.48f;
    [SerializeField] private float endRadius = 0.015f;
    [SerializeField] private float ringWidth = 0.03f;
    [SerializeField] private AnimationCurve shrinkCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("Colors")]
    [SerializeField] private Color ringColor = new Color(0.2f, 0.95f, 1f, 1f);
    [SerializeField] private Color hitColor = new Color(0.45f, 1f, 0.5f, 1f);
    [SerializeField] private Color missColor = new Color(1f, 0.35f, 0.35f, 1f);

    [Header("Flash")]
    [SerializeField] private float flashSize = 0.12f;
    [SerializeField] private float hitFlashDuration = 0.12f;
    [SerializeField] private float missFlashDuration = 0.16f;

    private Material _runtimeMaterial;
    private double _targetHitDspTime = -1;
    private bool _prejudgeActive;
    private float _flash;
    private float _flashDecay;
    private float _flashMode;

    private void Awake()
    {
        EnsureMaterial();
        ApplyStaticProperties();
        HideRing();
    }

    private void OnDestroy()
    {
        if (_runtimeMaterial != null)
        {
            if (Application.isPlaying)
            {
                Destroy(_runtimeMaterial);
            }
            else
            {
                DestroyImmediate(_runtimeMaterial);
            }
        }
    }

    private void Update()
    {
        if (_runtimeMaterial == null)
        {
            EnsureMaterial();
            ApplyStaticProperties();
        }

        UpdatePrejudge();
        UpdateFlash();
    }

    public void StartPrejudge()
    {
        StartPrejudgeByDelay(preWindow);
    }

    public void StartPrejudgeByDelay(float delaySeconds)
    {
        _targetHitDspTime = AudioSettings.dspTime + Mathf.Max(0.01f, delaySeconds);
        _prejudgeActive = true;
        _flash = 0f;
        ApplyStaticProperties();
        _runtimeMaterial.SetFloat("_GlobalAlpha", 1f);
        _runtimeMaterial.SetFloat("_RingProgress", 0f);
    }

    public void StartPrejudgeAtDspTime(double dspTime)
    {
        _targetHitDspTime = dspTime;
        _prejudgeActive = true;
        _flash = 0f;
        ApplyStaticProperties();
        _runtimeMaterial.SetFloat("_GlobalAlpha", 1f);
        _runtimeMaterial.SetFloat("_RingProgress", 0f);
    }

    public void NotifyHit()
    {
        if (!_prejudgeActive)
        {
            TriggerFlash(false);
            return;
        }

        double delta = System.Math.Abs(AudioSettings.dspTime - _targetHitDspTime);
        TriggerFlash(delta <= goodWindow);
        _prejudgeActive = false;
    }

    private void UpdatePrejudge()
    {
        if (!_prejudgeActive || _runtimeMaterial == null)
        {
            return;
        }

        float remain = (float)(_targetHitDspTime - AudioSettings.dspTime);
        if (remain > preWindow)
        {
            _runtimeMaterial.SetFloat("_GlobalAlpha", 0f);
            return;
        }

        if (remain < -goodWindow)
        {
            _prejudgeActive = false;
            TriggerFlash(false);
            return;
        }

        float normalized = Mathf.InverseLerp(preWindow, 0f, Mathf.Max(0f, remain));
        float shaped = shrinkCurve.Evaluate(normalized);
        _runtimeMaterial.SetFloat("_GlobalAlpha", 1f);
        _runtimeMaterial.SetFloat("_RingProgress", shaped);
    }

    private void UpdateFlash()
    {
        if (_runtimeMaterial == null)
        {
            return;
        }

        if (_flash > 0f)
        {
            _flash = Mathf.Max(0f, _flash - _flashDecay * Time.deltaTime);
            _runtimeMaterial.SetFloat("_Flash", _flash);
            _runtimeMaterial.SetFloat("_GlobalAlpha", 1f);
            if (_flash <= 0f && !_prejudgeActive)
            {
                HideRing();
            }
        }
        else if (!_prejudgeActive)
        {
            HideRing();
        }
    }

    private void TriggerFlash(bool isHit)
    {
        if (_runtimeMaterial == null)
        {
            return;
        }

        _flash = 1f;
        _flashMode = isHit ? 0f : 1f;
        _flashDecay = 1f / Mathf.Max(0.01f, isHit ? hitFlashDuration : missFlashDuration);
        _runtimeMaterial.SetFloat("_Flash", _flash);
        _runtimeMaterial.SetFloat("_FlashMode", _flashMode);
        _runtimeMaterial.SetFloat("_RingProgress", 1f);
        _runtimeMaterial.SetFloat("_GlobalAlpha", 1f);
    }

    private void HideRing()
    {
        if (_runtimeMaterial == null)
        {
            return;
        }

        _runtimeMaterial.SetFloat("_Flash", 0f);
        _runtimeMaterial.SetFloat("_GlobalAlpha", 0f);
    }

    private void EnsureMaterial()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        if (targetRenderer == null)
        {
            return;
        }

        if (_runtimeMaterial != null)
        {
            return;
        }

        Shader shader = Shader.Find(ShaderName);
        if (shader == null)
        {
            Debug.LogError($"Shader not found: {ShaderName}", this);
            enabled = false;
            return;
        }

        _runtimeMaterial = new Material(shader)
        {
            name = "DrumPrejudgeRing_Runtime"
        };
        targetRenderer.material = _runtimeMaterial;
    }

    private void ApplyStaticProperties()
    {
        if (_runtimeMaterial == null)
        {
            return;
        }

        _runtimeMaterial.SetColor("_RingColor", ringColor);
        _runtimeMaterial.SetColor("_HitColor", hitColor);
        _runtimeMaterial.SetColor("_MissColor", missColor);
        _runtimeMaterial.SetFloat("_RingWidth", ringWidth);
        _runtimeMaterial.SetFloat("_StartRadius", startRadius);
        _runtimeMaterial.SetFloat("_EndRadius", endRadius);
        _runtimeMaterial.SetFloat("_FlashSize", flashSize);
        _runtimeMaterial.SetFloat("_FlashMode", 0f);
    }
}
