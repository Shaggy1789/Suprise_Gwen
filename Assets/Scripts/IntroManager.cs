using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controla la secuencia de introducción del juego.
/// Muestra logo, texto narrativo y transiciona al menú principal.
/// </summary>
public class IntroManager : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private CanvasGroup _canvasGroup;          // Para fade in/out
    [SerializeField] private Image _backgroundImage;            // Fondo opcional
    [SerializeField] private Image _logoImage;                  // Logo Spider Gwen
    [SerializeField] private TextMeshProUGUI _titleText;        // Título del juego
    [SerializeField] private TextMeshProUGUI _narrativeText;    // Texto de historia
    [SerializeField] private TextMeshProUGUI _skipText;         // "Presiona ESPACIO para continuar"

    [Header("Configuración de Tiempo")]
    [SerializeField] private float _fadeInDuration = 1.5f;
    [SerializeField] private float _titleDelay = 0.5f;
    [SerializeField] private float _narrativeDelay = 2f;
    [SerializeField] private float _skipTextDelay = 3f;
    [SerializeField] private float _autoAdvanceDelay = 8f;      // Segundos antes de ir al menú

    [Header("Escena Destino")]
    [SerializeField] private string _nextSceneName = "Menu";

    private bool _hasStarted = false;
    private bool _skipped = false;
    private float _timer = 0f;

    private void Start()
    {
        // Inicializar todo invisible
        SetAlpha(_canvasGroup, 0f);
        SetAlpha(_logoImage, 0f);
        SetAlpha(_titleText, 0f);
        SetAlpha(_narrativeText, 0f);
        SetAlpha(_skipText, 0f);

        _canvasGroup.gameObject.SetActive(true);
        _hasStarted = true;
    }

    private void Update()
    {
        if (!_hasStarted || _skipped) return;

        _timer += Time.deltaTime;

        // Detectar input para saltar (Espacio, Click, Enter, Gamepad A)
        if (Input.GetKeyDown(KeyCode.Space) || 
            Input.GetMouseButtonDown(0) || 
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.JoystickButton0))
        {
            SkipIntro();
        }

        // Auto-avanzar tras el tiempo configurado
        if (_timer >= _autoAdvanceDelay)
        {
            LoadNextScene();
        }
    }

    private void SetAlpha(Graphic graphic, float alpha)
    {
        if (graphic != null)
        {
            var color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }

    private void SetAlpha(CanvasGroup group, float alpha)
    {
        if (group != null) group.alpha = alpha;
    }

    /// <summary>
    /// Saltar la intro inmediatamente
    /// </summary>
    public void SkipIntro()
    {
        if (_skipped) return;
        _skipped = true;
        LoadNextScene();
    }

    private async void LoadNextScene()
    {
        // Fade out rápido
        float elapsed = 0f;
        float fadeOutDuration = 0.5f;
        float startAlpha = _canvasGroup.alpha;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            _canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            await Awaitable.NextFrameAsync();
        }

        SceneManager.LoadScene(_nextSceneName);
    }

    /// <summary>
    /// Para testing: expone método público para botón UI
    /// </summary>
    public void OnSkipButtonPressed()
    {
        SkipIntro();
    }
}