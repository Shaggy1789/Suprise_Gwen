using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Editor script para configurar automáticamente la escena Introduction.
/// Ejecutar: Tools > Setup Intro Scene
/// </summary>
public class IntroSetup : EditorWindow
{
    [MenuItem("Tools/Setup Intro Scene")]
    public static void SetupIntroScene()
    {
        // Abrir la escena Introduction
        var scenePath = "Assets/Scenes/Introduction.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // 1. Crear/obtener EventSystem (necesario para UI)
        CreateEventSystem();

        // 2. Crear Canvas principal
        var canvasGO = CreateCanvas();

        // 3. Crear UI Elements
        CreateBackground(canvasGO.transform);
        CreateLogo(canvasGO.transform);
        CreateTitleText(canvasGO.transform);
        CreateNarrativeText(canvasGO.transform);
        CreateSkipText(canvasGO.transform);

        // 4. Crear GameObject IntroManager y asignar script
        var managerGO = new GameObject("IntroManager");
        var introManager = managerGO.AddComponent<IntroManager>();

        // 5. Asignar referencias en el Inspector
        var canvasGroup = canvasGO.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = canvasGO.AddComponent<CanvasGroup>();

        introManager.GetType().GetField("_canvasGroup", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, canvasGroup);

        // Buscar y asignar referencias UI
        var bg = canvasGO.transform.Find("Background")?.GetComponent<Image>();
        var logo = canvasGO.transform.Find("Logo")?.GetComponent<Image>();
        var title = canvasGO.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
        var narrative = canvasGO.transform.Find("NarrativeText")?.GetComponent<TextMeshProUGUI>();
        var skip = canvasGO.transform.Find("SkipText")?.GetComponent<TextMeshProUGUI>();

        introManager.GetType().GetField("_backgroundImage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, bg);
        introManager.GetType().GetField("_logoImage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, logo);
        introManager.GetType().GetField("_titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, title);
        introManager.GetType().GetField("_narrativeText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, narrative);
        introManager.GetType().GetField("_skipText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(introManager, skip);

        // 6. Configurar Main Camera para UI
        SetupCamera();

        // Guardar escena
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("✅ Escena Introduction configurada correctamente.");
        Debug.Log("📝 Nota: Asigna el sprite del logo en Logo (Image) y fondo en Background (Image) desde el Inspector.");
    }

    private static void CreateEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var esGO = new GameObject("EventSystem");
            esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            // Input System UI Module (si usa New Input System)
            var asm = System.AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name.Contains("UnityEngine.InputSystem"));
            if (asm != null)
            {
                var type = asm.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule");
                if (type != null) esGO.AddComponent(type);
            }
        }
    }

    private static GameObject CreateCanvas()
    {
        var canvasGO = new GameObject("IntroCanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();
        canvasGO.AddComponent<CanvasGroup>(); // Para fade

        // Añadir IntroManager al canvas también
        return canvasGO;
    }

    private static void CreateBackground(Transform parent)
    {
        var go = new GameObject("Background");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.05f, 0.05f, 0.1f, 1f); // Negro azulado oscuro
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void CreateLogo(Transform parent)
    {
        var go = new GameObject("Logo");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = Color.white;
        img.preserveAspect = true;
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, 80);
        rect.sizeDelta = new Vector2(400, 400);
        // TODO: Asignar sprite del logo Spider Gwen en el Inspector
    }

    private static void CreateTitleText(Transform parent)
    {
        var go = new GameObject("TitleText");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = "SPIDER GWEN";
        tmp.fontSize = 72;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.85f, 0.2f, 1f); // Dorado
        tmp.enableWordWrapping = false;
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -60);
        rect.sizeDelta = new Vector2(800, 100);
    }

    private static void CreateNarrativeText(Transform parent)
    {
        var go = new GameObject("NarrativeText");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = "Gwen Stacy fue mordida por una araña radiactiva...\nAhora protege Nueva York como Spider-Woman.\n\nPero un nuevo peligro acecha en las sombras...\n¿Estás listo para balancearte por la ciudad?";
        tmp.fontSize = 28;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.9f, 0.9f, 0.95f, 1f);
        tmp.enableWordWrapping = true;
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -180);
        rect.sizeDelta = new Vector2(700, 200);
    }

    private static void CreateSkipText(Transform parent)
    {
        var go = new GameObject("SkipText");
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = "Presiona ESPACIO o CLICK para continuar";
        tmp.fontSize = 20;
        tmp.fontStyle = FontStyles.Italic;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.6f, 0.6f, 0.7f, 1f);
        tmp.enableWordWrapping = false;
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -300);
        rect.sizeDelta = new Vector2(500, 40);
    }

    private static void SetupCamera()
    {
        var cam = FindObjectOfType<Camera>();
        if (cam != null)
        {
            // Asegurar que la cámara renderice UI
            cam.cullingMask |= (1 << LayerMask.NameToLayer("UI"));
        }
    }
}