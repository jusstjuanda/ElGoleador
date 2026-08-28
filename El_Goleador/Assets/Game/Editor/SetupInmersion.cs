using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

public static class SetupInmersionElGoleador
{
    private const string GUID_FUENTE_JUEGO = "8f586378b4e144a9851e7b34d9b748ee";

    [MenuItem("El Goleador/Reparar y mejorar UI")]
    public static void Ejecutar()
    {
        CareerSimulator sim = Object.FindFirstObjectByType<CareerSimulator>(FindObjectsInactive.Include);

        if (sim == null)
        {
            Debug.LogError("El Goleador: no se encontró CareerSimulator en la escena abierta.");
            return;
        }

        bool cambios = false;

        // -----------------------------------------------------
        // 1. TITULO / MEDIA DE PRETEMPORADA (dependencias rotas)
        // -----------------------------------------------------

        if (
            (sim.pretemporadaTituloText == null || sim.pretemporadaMediaText == null) &&
            sim.panelPretemporada != null
        )
        {
            Transform header = CrearHeaderPretemporada(sim.panelPretemporada.transform);

            if (sim.pretemporadaTituloText == null)
            {
                sim.pretemporadaTituloText = header.Find("Titulo").GetComponent<TMP_Text>();
            }

            if (sim.pretemporadaMediaText == null)
            {
                sim.pretemporadaMediaText = header.Find("Media").GetComponent<TMP_Text>();
            }

            cambios = true;

            Debug.Log("El Goleador: creado el titulo y la media de pretemporada.");
        }

        // -----------------------------------------------------
        // 2. PANEL DE EVENTOS / NOTIFICACIONES
        // -----------------------------------------------------

        if (sim.eventoPanel == null && sim.panelCarrera != null)
        {
            GameObject panelEvento = CrearEventoPanel(sim.panelCarrera.transform);

            sim.eventoPanel = panelEvento;
            sim.eventoTextoUI = panelEvento.GetComponentInChildren<TMP_Text>(true);

            cambios = true;

            Debug.Log("El Goleador: creado el panel de notificaciones (eventos de temporada).");
        }

        // -----------------------------------------------------
        // 3. PANEL DE DECISION INTERACTIVA (LESION, ETC.)
        // -----------------------------------------------------

        if (sim.decisionPanel == null && sim.panelCarrera != null)
        {
            GameObject panelDecision = CrearDecisionPanel(
                sim.panelCarrera.transform,
                out TMP_Text textoPregunta,
                out UnityEngine.UI.Button botonA,
                out TMP_Text labelA,
                out UnityEngine.UI.Button botonB,
                out TMP_Text labelB
            );

            sim.decisionPanel = panelDecision;
            sim.decisionTextoUI = textoPregunta;
            sim.decisionBotonA = botonA;
            sim.decisionBotonALabel = labelA;
            sim.decisionBotonB = botonB;
            sim.decisionBotonBLabel = labelB;

            cambios = true;

            Debug.Log("El Goleador: creado el panel de decisiones interactivas.");
        }

        // -----------------------------------------------------
        // 4. AUDIO SOURCE PARA SONIDOS
        // -----------------------------------------------------

        if (sim.audioSource == null)
        {
            AudioSource fuenteAudio = sim.GetComponent<AudioSource>();

            if (fuenteAudio == null)
            {
                fuenteAudio = sim.gameObject.AddComponent<AudioSource>();
            }

            fuenteAudio.playOnAwake = false;

            sim.audioSource = fuenteAudio;

            cambios = true;

            Debug.Log("El Goleador: agregado AudioSource (asigna los AudioClip en el Inspector para tener sonido).");
        }

        // -----------------------------------------------------
        // 5. TAMAÑOS DE TEXTO (AUTO-SIZE PARA QUE NUNCA SE SALGA)
        // -----------------------------------------------------

        int textosAjustados = AplicarAutoSizeATodosLosTextos();

        if (textosAjustados > 0)
        {
            cambios = true;
        }

        if (cambios)
        {
            EditorUtility.SetDirty(sim);
            EditorSceneManager.MarkSceneDirty(sim.gameObject.scene);

            Debug.Log("El Goleador: listo. Revisa el Inspector y guarda la escena (Ctrl+S).");
        }
        else
        {
            Debug.Log("El Goleador: no había nada que reparar.");
        }
    }


    // =========================================================
    // AUTO-SIZE: QUE NINGUN TEXTO SE SALGA DE SU CAJA
    // =========================================================

    [MenuItem("El Goleador/Arreglar tamaños de texto (Auto-Size)")]
    public static void ArreglarTamanosDeTextoMenu()
    {
        int total = AplicarAutoSizeATodosLosTextos();

        if (total > 0)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        Debug.Log("El Goleador: auto-size aplicado a " + total + " texto(s) TMP.");
    }


    private static int AplicarAutoSizeATodosLosTextos()
    {
        TMP_Text[] todos =
            Object.FindObjectsByType<TMP_Text>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        int contador = 0;

        foreach (TMP_Text texto in todos)
        {
            Undo.RecordObject(texto, "Auto Size TMP");

            float tamanoActual =
                texto.fontSize > 0 ? texto.fontSize : 36f;

            texto.enableAutoSizing = true;
            texto.fontSizeMin = Mathf.Max(8f, tamanoActual * 0.35f);
            texto.fontSizeMax = tamanoActual;
            texto.overflowMode = TextOverflowModes.Truncate;

            EditorUtility.SetDirty(texto);

            contador++;
        }

        return contador;
    }


    // =========================================================
    // CREAR HEADER DE PRETEMPORADA (EDAD + MEDIA)
    // =========================================================

    private static Transform CrearHeaderPretemporada(Transform panelPretemporada)
    {
        GameObject contenedor = new GameObject("HeaderPretemporada", typeof(RectTransform));
        contenedor.transform.SetParent(panelPretemporada, false);

        RectTransform contRt = contenedor.GetComponent<RectTransform>();
        contRt.anchorMin = new Vector2(0.5f, 0.5f);
        contRt.anchorMax = new Vector2(0.5f, 0.5f);
        contRt.pivot = new Vector2(0.5f, 0.5f);
        contRt.sizeDelta = new Vector2(1150, 130);
        contRt.anchoredPosition = new Vector2(0, 360);

        CrearTextoTMP(
            contenedor.transform,
            "Titulo",
            "16 AÑOS",
            40,
            new Vector2(0, 32),
            new Vector2(1150, 55)
        );

        CrearTextoTMP(
            contenedor.transform,
            "Media",
            "MEDIA 60",
            28,
            new Vector2(0, -28),
            new Vector2(1150, 45)
        );

        return contenedor.transform;
    }


    // =========================================================
    // CREAR PANEL DE EVENTOS (TOAST / NOTIFICACION)
    // =========================================================

    private static GameObject CrearEventoPanel(Transform panelCarrera)
    {
        GameObject panel = new GameObject("EventoPanel", typeof(RectTransform));
        panel.transform.SetParent(panelCarrera, false);

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(1000, 100);
        rt.anchoredPosition = new Vector2(0, -20);

        UnityEngine.UI.Image fondo = panel.AddComponent<UnityEngine.UI.Image>();
        fondo.color = new Color(0f, 0f, 0f, 0.95f);

        CanvasGroup grupo = panel.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        GameObject textoGO = CrearTextoTMP(
            panel.transform,
            "EventoTexto",
            "",
            30,
            Vector2.zero,
            new Vector2(940, 90)
        );

        TMP_Text tmp = textoGO.GetComponent<TMP_Text>();
        tmp.enableWordWrapping = true;

        panel.SetActive(false);

        return panel;
    }


    // =========================================================
    // CREAR PANEL DE DECISION (PREGUNTA + 2 BOTONES)
    // =========================================================

    private static GameObject CrearDecisionPanel(
        Transform panelCarrera,
        out TMP_Text textoPregunta,
        out UnityEngine.UI.Button botonA,
        out TMP_Text labelA,
        out UnityEngine.UI.Button botonB,
        out TMP_Text labelB
    )
    {
        GameObject panel = new GameObject("DecisionPanel", typeof(RectTransform));
        panel.transform.SetParent(panelCarrera, false);

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(900, 380);
        rt.anchoredPosition = Vector2.zero;

        UnityEngine.UI.Image fondo = panel.AddComponent<UnityEngine.UI.Image>();
        fondo.color = new Color(0.05f, 0.05f, 0.05f, 0.92f);

        CanvasGroup grupo = panel.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;

        GameObject textoGO = CrearTextoTMP(
            panel.transform,
            "Pregunta",
            "¿Qué decides hacer?",
            32,
            new Vector2(0, 110),
            new Vector2(820, 160)
        );

        TMP_Text tmpPregunta = textoGO.GetComponent<TMP_Text>();
        tmpPregunta.enableWordWrapping = true;
        textoPregunta = tmpPregunta;

        botonA = CrearBoton(
            panel.transform,
            "BotonA",
            "OPCION A",
            new Vector2(0, -60),
            new Vector2(760, 90),
            out labelA
        );

        botonB = CrearBoton(
            panel.transform,
            "BotonB",
            "OPCION B",
            new Vector2(0, -160),
            new Vector2(760, 90),
            out labelB
        );

        panel.SetActive(false);

        return panel;
    }


    private static UnityEngine.UI.Button CrearBoton(
        Transform padre,
        string nombre,
        string textoInicial,
        Vector2 posicion,
        Vector2 tamanoRect,
        out TMP_Text label
    )
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tamanoRect;
        rt.anchoredPosition = posicion;

        UnityEngine.UI.Image fondo = go.AddComponent<UnityEngine.UI.Image>();
        fondo.color = new Color(0.15f, 0.45f, 0.85f, 1f);

        UnityEngine.UI.Button boton = go.AddComponent<UnityEngine.UI.Button>();
        boton.targetGraphic = fondo;

        GameObject textoGO = CrearTextoTMP(
            go.transform,
            "Texto",
            textoInicial,
            28,
            Vector2.zero,
            tamanoRect
        );

        label = textoGO.GetComponent<TMP_Text>();
        label.enableWordWrapping = true;

        return boton;
    }


    // =========================================================
    // HELPER: CREAR UN TEXTO TMP
    // =========================================================

    private static GameObject CrearTextoTMP(
        Transform padre,
        string nombre,
        string textoInicial,
        float tamanoFuente,
        Vector2 posicion,
        Vector2 tamanoRect
    )
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tamanoRect;
        rt.anchoredPosition = posicion;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = textoInicial;
        tmp.fontSize = tamanoFuente;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        TMP_FontAsset fuente = ObtenerFuenteDelJuego();

        if (fuente != null)
        {
            tmp.font = fuente;
        }

        return go;
    }


    private static TMP_FontAsset ObtenerFuenteDelJuego()
    {
        string ruta = AssetDatabase.GUIDToAssetPath(GUID_FUENTE_JUEGO);

        if (string.IsNullOrEmpty(ruta))
        {
            return null;
        }

        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ruta);
    }
}
