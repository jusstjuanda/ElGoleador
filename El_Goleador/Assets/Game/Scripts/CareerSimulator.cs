using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CareerSimulator : MonoBehaviour
{
    // =========================================================
    // 1. DATOS DE LOS EQUIPOS
    // =========================================================

    [System.Serializable]
    public class ClubData
    {
        public string nombre;
        public Sprite escudo;
    }

    [Header("LISTA DE EQUIPOS")]
    public List<ClubData> clubes = new List<ClubData>();


    // =========================================================
    // 2. PANTALLAS
    // =========================================================

    [Header("PANTALLAS")]
    public GameObject panelInicio;
    public GameObject panelCarrera;
    public GameObject panelMercado;
    public GameObject panelPretemporada;


    // =========================================================
    // 3. INICIO
    // =========================================================

    [Header("INICIO")]
    public TMP_InputField nombreInput;
    public TMP_Dropdown equipoDropdown;
    public Button comenzarButton;


    // =========================================================
    // 4. CARRERA
    // =========================================================

    [Header("CARRERA - DATOS DEL JUGADOR")]
    public TMP_Text nombreJugadorText;
    public TMP_Text edadText;
    public TMP_Text ritmoText;
    public TMP_Text tiroText;
    public TMP_Text paseText;
    public TMP_Text defensaText;
    public TMP_Text fisicoText;
    public TMP_Text mediaText;

    [Header("CARRERA - ESTADISTICAS")]
    public TMP_Text partidosText;
    public TMP_Text golesText;
    public TMP_Text asistenciasText;

    [Header("CARRERA - RESULTADOS")]
    public TMP_Text ligaResultadoText;
    public TMP_Text copaResultadoText;
    public TMP_Text libertadoresResultadoText;

    [Header("CARRERA - TOTALES")]
    public TMP_Text partidosTotalesText;
    public TMP_Text golesTotalesText;
    public TMP_Text asistenciasTotalesText;

    [Header("CARRERA - ESCUDO")]
    public Image escudoCarreraImage;

    [Header("CARRERA - BOTON")]
    public Button irMercadoButton;


    // =========================================================
    // 5. MERCADO DE PASES
    // =========================================================

    [Header("MERCADO DE PASES")]
    public Button[] botonesMercado = new Button[4];
    public Image[] escudosMercado = new Image[4];
    public TMP_Text[] nombresMercado = new TMP_Text[4];
    public TMP_Text[] salariosMercado = new TMP_Text[4];


    // =========================================================
    // 6. PRETEMPORADA
    // =========================================================

    [Header("PRETEMPORADA")]
    public TMP_Text pretemporadaTituloText;
    public TMP_Text pretemporadaMediaText;

    [Header("OPCIONES DE ENTRENAMIENTO")]
    public Button[] botonesPretemporada = new Button[4];
    public TMP_Text[] estadisticasPretemporada = new TMP_Text[4];
    public TMP_Text[] mejorasPretemporada = new TMP_Text[4];


    // =========================================================
    // 6.5 EVENTOS Y SONIDO (INMERSION)
    // =========================================================

    [Header("EVENTO / NOTIFICACION")]
    public GameObject eventoPanel;
    public TMP_Text eventoTextoUI;

    [Header("SONIDO")]
    public AudioSource audioSource;
    public AudioClip sonidoClick;
    public AudioClip sonidoEntrenar;
    public AudioClip sonidoGol;
    public AudioClip sonidoTitulo;
    public AudioClip sonidoRetiro;

    [Header("DECISION INTERACTIVA")]
    public GameObject decisionPanel;
    public TMP_Text decisionTextoUI;
    public Button decisionBotonA;
    public TMP_Text decisionBotonALabel;
    public Button decisionBotonB;
    public TMP_Text decisionBotonBLabel;

    [Header("MINIJUEGO: PRECISION (TIMING)")]
    public GameObject precisionPanel;
    public TMP_Text precisionTituloUI;
    public RectTransform precisionBarraFondo;
    public RectTransform precisionCursor;
    public Button precisionBotonAccion;
    public TMP_Text precisionBotonAccionLabel;


    // =========================================================
    // 7. ESTADISTICAS DEL JUGADOR
    // =========================================================

    private struct PlayerStats
    {
        public int ritmo;
        public int tiro;
        public int pase;
        public int defensa;
        public int fisico;

        public int Overall
        {
            get
            {
                return Mathf.RoundToInt(
                    (
                        ritmo +
                        tiro +
                        pase +
                        defensa +
                        fisico
                    ) / 5f
                );
            }
        }
    }

    private PlayerStats stats;

    private string playerName = "Jugador";
    private int age = 16;

    private ClubData clubActual;

    private ClubData[] clubesMercado = new ClubData[4];


    // =========================================================
    // 8. ESTADISTICAS DE TEMPORADA
    // =========================================================

    private int partidosTemporada;
    private int golesTemporada;
    private int asistenciasTemporada;

    private int totalPartidos;
    private int totalGoles;
    private int totalAsistencias;

    private int titulosLiga;
    private int titulosCopa;
    private int titulosLibertadores;

    private int popularidad = 50;

    private bool retirado = false;

    private const int EDAD_RETIRO = 35;

    private Coroutine eventoCoroutineActual;

    private static readonly HashSet<string> ClubesGrandes = new HashSet<string>
    {
        "Atletico Nacional",
        "Millonarios",
        "America De Cali",
        "Independiente Santa Fe",
        "Independiente Medellin",
        "Deportivo Cali",
        "Atletico Junior"
    };

    private bool logro50Goles;
    private bool logro100Goles;
    private bool logro200Goles;
    private bool logroPrimerTitulo;
    private bool logroTricampeon;
    private bool logroPenalista;

    private int penalesAnotados;


    // =========================================================
    // 9. DATOS INTERNOS DE PRETEMPORADA
    // =========================================================

    // 0 = Ritmo
    // 1 = Tiro
    // 2 = Pase
    // 3 = Defensa
    // 4 = Físico

    private int[] atributosPretemporada = new int[4];

    // IMPORTANTE:
    // Este array NO aparece en el Inspector.
    // Guarda los números de mejora.
    private int[] valoresMejoraPretemporada = new int[4];


    // =========================================================
    // 10. START
    // =========================================================

    private void Start()
    {
        AsegurarUIInmersiva();

        ConfigurarBotones();
        PrepararDropdownEquipos();
        MostrarPantallaInicio();

        if (eventoPanel != null)
        {
            eventoPanel.SetActive(false);
        }

        if (decisionPanel != null)
        {
            decisionPanel.SetActive(false);
        }

        if (precisionPanel != null)
        {
            precisionPanel.SetActive(false);
        }
    }


    // =========================================================
    // 11. CONFIGURAR BOTONES
    // =========================================================

    private void ConfigurarBotones()
    {
        // -----------------------------------------------------
        // COMENZAR
        // -----------------------------------------------------

        if (comenzarButton != null)
        {
            comenzarButton.onClick.RemoveAllListeners();

            comenzarButton.onClick.AddListener(
                () =>
                {
                    ReproducirSonido(sonidoClick);
                    IniciarCarrera();
                }
            );
        }


        // -----------------------------------------------------
        // MERCADO
        // -----------------------------------------------------

        if (irMercadoButton != null)
        {
            irMercadoButton.onClick.RemoveAllListeners();

            irMercadoButton.onClick.AddListener(
                () =>
                {
                    ReproducirSonido(sonidoClick);
                    AbrirMercado();
                }
            );
        }


        // -----------------------------------------------------
        // BOTONES PRETEMPORADA
        // -----------------------------------------------------

        if (botonesPretemporada != null)
        {
            for (
                int i = 0;
                i < botonesPretemporada.Length;
                i++
            )
            {
                int indice = i;

                if (botonesPretemporada[i] != null)
                {
                    botonesPretemporada[i]
                        .onClick
                        .RemoveAllListeners();

                    botonesPretemporada[i]
                        .onClick
                        .AddListener(
                            () =>
                            {
                                ReproducirSonido(sonidoClick);
                                ElegirEntrenamiento(indice);
                            }
                        );
                }
            }
        }


        // -----------------------------------------------------
        // BOTONES MERCADO
        // -----------------------------------------------------

        if (botonesMercado != null)
        {
            for (
                int i = 0;
                i < botonesMercado.Length;
                i++
            )
            {
                int indice = i;

                if (botonesMercado[i] != null)
                {
                    botonesMercado[i]
                        .onClick
                        .RemoveAllListeners();

                    botonesMercado[i]
                        .onClick
                        .AddListener(
                            () =>
                            {
                                ReproducirSonido(sonidoClick);
                                ElegirEquipoMercado(indice);
                            }
                        );
                }
            }
        }
    }


    // =========================================================
    // 12. DROPDOWN DE EQUIPOS
    // =========================================================

    private void PrepararDropdownEquipos()
    {
        if (equipoDropdown == null)
            return;

        equipoDropdown.ClearOptions();

        List<string> nombres =
            new List<string>();

        foreach (ClubData club in clubes)
        {
            if (club != null)
            {
                nombres.Add(club.nombre);
            }
        }

        if (nombres.Count == 0)
        {
            nombres.Add("No hay equipos");
        }

        equipoDropdown.AddOptions(nombres);
    }


    // =========================================================
    // 13. INICIAR CARRERA
    // =========================================================

    public void IniciarCarrera()
    {
        if (
            clubes == null ||
            clubes.Count == 0
        )
        {
            Debug.LogError(
                "Debes agregar equipos en la lista 'Clubes'."
            );

            return;
        }

        if (nombreInput == null)
        {
            Debug.LogError(
                "Falta asignar el TMP_InputField del nombre."
            );

            return;
        }

        playerName =
            nombreInput.text.Trim();

        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Jugador";
        }

        int indiceEquipo = 0;

        if (equipoDropdown != null)
        {
            indiceEquipo =
                equipoDropdown.value;
        }

        if (
            indiceEquipo < 0 ||
            indiceEquipo >= clubes.Count
        )
        {
            indiceEquipo = 0;
        }

        clubActual =
            clubes[indiceEquipo];

        age = 16;

        stats = new PlayerStats
        {
            ritmo = Random.Range(45, 76),
            tiro = Random.Range(40, 76),
            pase = Random.Range(40, 76),
            defensa = Random.Range(40, 76),
            fisico = Random.Range(45, 76)
        };

        partidosTemporada = 0;
        golesTemporada = 0;
        asistenciasTemporada = 0;

        totalPartidos = 0;
        totalGoles = 0;
        totalAsistencias = 0;

        titulosLiga = 0;
        titulosCopa = 0;
        titulosLibertadores = 0;

        popularidad = 50;

        retirado = false;

        logro50Goles = false;
        logro100Goles = false;
        logro200Goles = false;
        logroPrimerTitulo = false;
        logroTricampeon = false;
        logroPenalista = false;

        penalesAnotados = 0;

        if (precisionPanel != null)
        {
            precisionPanel.SetActive(false);
        }

        if (decisionPanel != null)
        {
            decisionPanel.SetActive(false);
        }

        if (irMercadoButton != null)
        {
            TMP_Text etiquetaMercado =
                irMercadoButton.GetComponentInChildren<TMP_Text>();

            if (etiquetaMercado != null)
            {
                etiquetaMercado.text = "IR AL MERCADO";
            }
        }

        ActualizarPantallaCarrera();

        MostrarPantallaCarrera();

        MostrarEvento(
            "¡Bienvenido a " +
            clubActual.nombre +
            ", " +
            playerName +
            "!"
        );

        SimularTemporada();
    }


    // =========================================================
    // 14. SIMULAR TEMPORADA
    // =========================================================

    private void SimularTemporada()
    {
        // -----------------------------------------------------
        // DECLIVE POR EDAD
        // -----------------------------------------------------

        if (age >= 30)
        {
            int declive = Random.Range(1, 3);

            stats.ritmo = Mathf.Clamp(stats.ritmo - declive, 1, 99);
            stats.fisico = Mathf.Clamp(stats.fisico - declive, 1, 99);
        }


        // -----------------------------------------------------
        // PARTIDOS
        // -----------------------------------------------------

        float rendimientoFisico =
            (stats.ritmo +
             stats.fisico) / 2f;

        float probabilidadTitularidad =
            Mathf.Clamp01(
                0.35f +
                rendimientoFisico / 150f
            );

        int partidosMaximos = 38;

        int partidosBase =
            Mathf.Clamp(
                Mathf.RoundToInt(
                    partidosMaximos *
                    probabilidadTitularidad +
                    Random.Range(-3f, 4f)
                ),
                5,
                partidosMaximos
            );


        // -----------------------------------------------------
        // EVENTO ALEATORIO DE TEMPORADA
        // -----------------------------------------------------

        string eventoTemporada = null;

        float suerteEvento = Random.value;

        if (suerteEvento < 0.12f)
        {
            MostrarDecisionLesion(partidosBase);

            return;
        }
        else if (suerteEvento < 0.25f)
        {
            MostrarMinijuegoPenal(partidosBase);

            return;
        }
        else if (suerteEvento < 0.38f)
        {
            MostrarMinijuegoManoAMano(partidosBase);

            return;
        }
        else if (suerteEvento < 0.55f)
        {
            popularidad =
                Mathf.Clamp(popularidad + 6, 0, 100);

            eventoTemporada =
                "📰 La prensa colombiana destaca tu nivel esta temporada.";
        }
        else if (suerteEvento < 0.72f)
        {
            partidosBase =
                Mathf.Min(
                    partidosMaximos,
                    partidosBase + 2
                );

            eventoTemporada =
                "💪 Ganaste continuidad y te ganaste la titularidad.";
        }
        else if (suerteEvento < 0.88f)
        {
            popularidad =
                Mathf.Clamp(popularidad - 5, 0, 100);

            eventoTemporada =
                "😠 La hinchada critica tu bajo rendimiento.";
        }

        ContinuarSimulacionTemporada(partidosBase, eventoTemporada);
    }


    // =========================================================
    // 14.1 DECISION: LESION (INTERACTIVO)
    // =========================================================

    private void MostrarDecisionLesion(
        int partidosBase
    )
    {
        if (
            decisionPanel == null ||
            decisionTextoUI == null ||
            decisionBotonA == null ||
            decisionBotonB == null
        )
        {
            int partidosPerdidos = Random.Range(3, 8);

            int partidosFinal =
                Mathf.Max(5, partidosBase - partidosPerdidos);

            string eventoAutomatico =
                "🤕 Sufriste una lesión y te perdiste " +
                partidosPerdidos +
                " partidos.";

            ContinuarSimulacionTemporada(
                partidosFinal,
                eventoAutomatico
            );

            return;
        }

        decisionPanel.SetActive(true);

        StartCoroutine(FadeInPanel(decisionPanel));

        decisionTextoUI.text =
            "🤕 Sentiste una molestia física.\n¿Qué decides hacer?";

        if (decisionBotonALabel != null)
        {
            decisionBotonALabel.text = "JUGAR IGUAL\n(arriesgas más)";
        }

        if (decisionBotonBLabel != null)
        {
            decisionBotonBLabel.text = "CUIDARTE\n(menos partidos, mejor recuperación)";
        }

        decisionBotonA.onClick.RemoveAllListeners();

        decisionBotonA.onClick.AddListener(
            () =>
            {
                ReproducirSonido(sonidoClick);

                OcultarDecision();

                int partidosFinal = partidosBase;

                string evento;

                if (Random.value < 0.35f)
                {
                    int perdidos = Random.Range(6, 12);

                    partidosFinal =
                        Mathf.Max(5, partidosBase - perdidos);

                    evento =
                        "🤕 Jugaste lesionado y la molestia se agravó. Perdiste " +
                        perdidos +
                        " partidos.";
                }
                else
                {
                    popularidad =
                        Mathf.Clamp(popularidad + 4, 0, 100);

                    evento =
                        "💪 Jugaste con dolor y la hinchada valoró tu entrega.";
                }

                ContinuarSimulacionTemporada(
                    partidosFinal,
                    evento
                );
            }
        );

        decisionBotonB.onClick.RemoveAllListeners();

        decisionBotonB.onClick.AddListener(
            () =>
            {
                ReproducirSonido(sonidoClick);

                OcultarDecision();

                int perdidos = Random.Range(3, 6);

                int partidosFinal =
                    Mathf.Max(5, partidosBase - perdidos);

                stats.fisico =
                    Mathf.Clamp(stats.fisico + 1, 1, 99);

                string evento =
                    "🩹 Te cuidaste, perdiste " +
                    perdidos +
                    " partidos pero recuperaste algo de físico.";

                ContinuarSimulacionTemporada(
                    partidosFinal,
                    evento
                );
            }
        );
    }


    private void OcultarDecision()
    {
        if (decisionPanel != null)
        {
            decisionPanel.SetActive(false);
        }
    }


    // =========================================================
    // 14.1B MINIJUEGO DE PRECISION (TIMING) - MOTOR GENERICO
    // =========================================================
    //
    // Un cursor se mueve solo de lado a lado. El jugador debe
    // tocar el botón en el momento justo para acertar. Se usa
    // para el penal y para el mano a mano con el arquero.

    private Coroutine precisionCoroutineActual;
    private System.Action<float> precisionCallback;

    private void IniciarMinijuegoPrecision(
        string titulo,
        string textoBoton,
        float velocidad,
        System.Action<float> callback
    )
    {
        bool uiDisponible =
            precisionPanel != null &&
            precisionCursor != null &&
            precisionBarraFondo != null &&
            precisionBotonAccion != null;

        if (!uiDisponible)
        {
            callback(Random.Range(-1f, 1f));

            return;
        }

        precisionPanel.SetActive(true);

        StartCoroutine(FadeInPanel(precisionPanel));

        if (precisionTituloUI != null)
        {
            precisionTituloUI.text = titulo;
        }

        if (precisionBotonAccionLabel != null)
        {
            precisionBotonAccionLabel.text = textoBoton;
        }

        precisionCallback = callback;

        precisionBotonAccion.onClick.RemoveAllListeners();

        precisionBotonAccion.onClick.AddListener(
            () =>
            {
                ReproducirSonido(sonidoClick);

                DetenerYResolverPrecision();
            }
        );

        if (precisionCoroutineActual != null)
        {
            StopCoroutine(precisionCoroutineActual);
        }

        precisionCoroutineActual =
            StartCoroutine(MoverCursorPrecision(velocidad));
    }


    private IEnumerator MoverCursorPrecision(
        float velocidad
    )
    {
        float mitadAncho =
            precisionBarraFondo.rect.width / 2f;

        while (true)
        {
            float t = Mathf.Sin(Time.time * velocidad);

            precisionCursor.anchoredPosition =
                new Vector2(
                    t * mitadAncho,
                    precisionCursor.anchoredPosition.y
                );

            yield return null;
        }
    }


    private void DetenerYResolverPrecision()
    {
        if (precisionCoroutineActual != null)
        {
            StopCoroutine(precisionCoroutineActual);

            precisionCoroutineActual = null;
        }

        float mitadAncho =
            precisionBarraFondo.rect.width / 2f;

        float resultado =
            mitadAncho > 0f
                ? Mathf.Clamp(
                    precisionCursor.anchoredPosition.x / mitadAncho,
                    -1f,
                    1f
                )
                : 0f;

        precisionPanel.SetActive(false);

        System.Action<float> callback = precisionCallback;

        precisionCallback = null;

        callback?.Invoke(resultado);
    }


    // =========================================================
    // 14.1C MINIJUEGO: PENAL
    // =========================================================

    private void MostrarMinijuegoPenal(
        int partidosBase
    )
    {
        IniciarMinijuegoPrecision(
            "🎯 ¡PENAL A TU FAVOR!\nToca DISPARAR justo al centro para no fallar.",
            "¡DISPARAR!",
            Random.Range(2.4f, 3.4f),
            (precision) => ResolverPenal(precision, partidosBase)
        );
    }


    private void ResolverPenal(
        float precision,
        int partidosBase
    )
    {
        float distancia = Mathf.Abs(precision);

        float margenGol =
            Mathf.Lerp(0.35f, 0.65f, stats.tiro / 100f);

        bool acierto = distancia <= margenGol;

        string evento;

        if (acierto)
        {
            penalesAnotados++;

            popularidad = Mathf.Clamp(popularidad + 5, 0, 100);

            evento =
                distancia < 0.15f
                    ? "🎯⚽ ¡GOLAZO DE PENAL! La clavaste en el ángulo perfecto."
                    : "🎯⚽ ¡GOL DE PENAL! El arquero se tiró para el otro lado.";
        }
        else
        {
            popularidad = Mathf.Clamp(popularidad - 3, 0, 100);

            evento = "🎯🧤 Te apuraste con el disparo y el arquero atajó el penal.";
        }

        ContinuarSimulacionTemporada(partidosBase, evento);
    }


    // =========================================================
    // 14.1D MINIJUEGO: MANO A MANO CON EL ARQUERO
    // =========================================================

    private void MostrarMinijuegoManoAMano(
        int partidosBase
    )
    {
        IniciarMinijuegoPrecision(
            "🥅 ¡QUEDASTE SOLO ANTE EL ARQUERO!\nToca DEFINIR en el momento justo.",
            "¡DEFINIR!",
            Random.Range(3.2f, 4.4f),
            (precision) => ResolverManoAMano(precision, partidosBase)
        );
    }


    private void ResolverManoAMano(
        float precision,
        int partidosBase
    )
    {
        float distancia = Mathf.Abs(precision);

        float margenGol =
            Mathf.Lerp(0.20f, 0.45f, stats.tiro / 100f);

        bool acierto = distancia <= margenGol;

        string evento;

        if (acierto)
        {
            popularidad = Mathf.Clamp(popularidad + 7, 0, 100);

            evento =
                distancia < 0.10f
                    ? "🥅⚽ ¡DEFINICIÓN DE CRACK! Se la picaste al arquero en el mano a mano."
                    : "🥅⚽ ¡GOL! Definiste bien en el mano a mano.";
        }
        else
        {
            popularidad = Mathf.Clamp(popularidad - 2, 0, 100);

            evento = "🥅🧤 Te apuraste en la definición y el arquero achicó bien.";
        }

        ContinuarSimulacionTemporada(partidosBase, evento);
    }


    // =========================================================
    // 14.2 CONTINUAR SIMULACION DE TEMPORADA
    // =========================================================

    private void ContinuarSimulacionTemporada(
        int partidosFinal,
        string eventoTemporada
    )
    {
        partidosTemporada = partidosFinal;

        // -----------------------------------------------------
        // GOLES
        // -----------------------------------------------------

        float probabilidadGolPorPartido =
            Mathf.Lerp(
                0.04f,
                0.30f,
                stats.tiro / 100f
            );

        golesTemporada = 0;

        for (
            int i = 0;
            i < partidosTemporada;
            i++
        )
        {
            if (
                Random.value <
                probabilidadGolPorPartido
            )
            {
                golesTemporada++;
            }
        }


        // -----------------------------------------------------
        // ASISTENCIAS
        // -----------------------------------------------------

        float probabilidadAsistenciaPorPartido =
            Mathf.Lerp(
                0.03f,
                0.25f,
                stats.pase / 100f
            );

        asistenciasTemporada = 0;

        for (
            int i = 0;
            i < partidosTemporada;
            i++
        )
        {
            if (
                Random.value <
                probabilidadAsistenciaPorPartido
            )
            {
                asistenciasTemporada++;
            }
        }


        // -----------------------------------------------------
        // RENDIMIENTO
        // -----------------------------------------------------

        float rendimientoOfensivo =
            (stats.tiro * 0.45f) +
            (stats.pase * 0.25f) +
            (stats.ritmo * 0.15f) +
            (stats.fisico * 0.15f);

        float rendimientoTemporada =
            Mathf.Clamp(
                (rendimientoOfensivo * 0.55f) +
                (golesTemporada * 2.5f) +
                (asistenciasTemporada * 2f) +
                (partidosTemporada * 0.5f),
                0f,
                100f
            );


        // -----------------------------------------------------
        // PROBABILIDADES
        // -----------------------------------------------------

        float bonusClubGrande =
            EsClubGrande() ? 1.25f : 1f;

        float probLiga =
            Mathf.Clamp(
                (8f +
                stats.Overall * 0.35f +
                rendimientoTemporada * 0.20f) *
                bonusClubGrande,
                5f,
                65f
            );

        float probCopa =
            Mathf.Clamp(
                (5f +
                stats.Overall * 0.28f +
                rendimientoTemporada * 0.18f) *
                bonusClubGrande,
                3f,
                55f
            );

        float probLibertadores =
            Mathf.Clamp(
                (2f +
                stats.Overall * 0.18f +
                rendimientoTemporada * 0.12f) *
                bonusClubGrande,
                1f,
                35f
            );


        // -----------------------------------------------------
        // LIGA
        // -----------------------------------------------------

        bool campeonLiga =
            Random.value * 100f <
            probLiga;

        if (campeonLiga)
        {
            titulosLiga++;
        }

        int posicionLiga;

        if (campeonLiga)
        {
            posicionLiga = 1;
        }
        else
        {
            posicionLiga =
                Random.Range(2, 21);
        }


        // -----------------------------------------------------
        // COPA
        // -----------------------------------------------------

        bool campeonCopa =
            Random.value * 100f <
            probCopa;

        if (campeonCopa)
        {
            titulosCopa++;
        }

        string resultadoCopa =
            GenerarResultadoCopa(
                campeonCopa
            );


        // -----------------------------------------------------
        // LIBERTADORES
        // -----------------------------------------------------

        bool campeonLibertadores =
            Random.value * 100f <
            probLibertadores;

        if (campeonLibertadores)
        {
            titulosLibertadores++;
        }

        string resultadoLibertadores =
            GenerarResultadoLibertadores(
                campeonLibertadores
            );


        // -----------------------------------------------------
        // POPULARIDAD
        // -----------------------------------------------------

        int rendimientoPopularidad =
            golesTemporada * 2 +
            asistenciasTemporada +
            Mathf.RoundToInt(
                partidosTemporada * 0.15f
            );

        float multiplicadorExigencia =
            EsClubGrande() ? 1.4f : 1f;

        popularidad =
            Mathf.Clamp(
                popularidad +
                Mathf.RoundToInt(
                    (rendimientoPopularidad / 4f) *
                    multiplicadorExigencia
                ),
                0,
                100
            );


        // -----------------------------------------------------
        // TOTALES
        // -----------------------------------------------------

        totalPartidos +=
            partidosTemporada;

        totalGoles +=
            golesTemporada;

        totalAsistencias +=
            asistenciasTemporada;


        // -----------------------------------------------------
        // RETIRO
        // -----------------------------------------------------

        retirado = age >= EDAD_RETIRO;


        // -----------------------------------------------------
        // LOGROS
        // -----------------------------------------------------

        string logroDesbloqueado = VerificarLogros();

        string sufijoLogro =
            logroDesbloqueado != null
                ? "\n\n" + logroDesbloqueado
                : "";


        // -----------------------------------------------------
        // NARRATIVA DE LA TEMPORADA
        // -----------------------------------------------------

        if (retirado)
        {
            ReproducirSonido(sonidoRetiro);

            bool esLeyenda =
                (titulosLiga + titulosCopa + titulosLibertadores) >= 3;

            MostrarEvento(
                (esLeyenda
                    ? "🎉👑 " + playerName + " se retira como una LEYENDA absoluta del fútbol colombiano.\n"
                    : "🎉 " + playerName + " se retira del fútbol profesional.\n") +
                titulosLiga + " Ligas · " +
                titulosCopa + " Copas · " +
                titulosLibertadores + " Libertadores\n" +
                totalGoles + " goles y " +
                totalAsistencias + " asistencias en " +
                totalPartidos + " partidos." +
                sufijoLogro,
                5f
            );

            if (irMercadoButton != null)
            {
                TMP_Text etiquetaMercado =
                    irMercadoButton.GetComponentInChildren<TMP_Text>();

                if (etiquetaMercado != null)
                {
                    etiquetaMercado.text = "NUEVA CARRERA";
                }
            }
        }
        else if (campeonLibertadores)
        {
            ReproducirSonido(sonidoTitulo);

            MostrarEvento("🏆🌎 ¡CAMPEÓN DE LA COPA LIBERTADORES!" + sufijoLogro);
        }
        else if (campeonLiga)
        {
            ReproducirSonido(sonidoTitulo);

            MostrarEvento("🏆 ¡CAMPEÓN DE LA LIGA COLOMBIANA!" + sufijoLogro);
        }
        else if (campeonCopa)
        {
            ReproducirSonido(sonidoTitulo);

            MostrarEvento("🏆 ¡CAMPEÓN DE LA COPA COLOMBIA!" + sufijoLogro);
        }
        else if (eventoTemporada != null)
        {
            ReproducirSonido(sonidoGol);

            MostrarEvento(eventoTemporada + sufijoLogro);
        }
        else
        {
            bool convocadoSeleccion =
                stats.Overall >= 75 &&
                popularidad >= 65 &&
                Random.value < 0.5f;

            if (convocadoSeleccion)
            {
                popularidad = Mathf.Clamp(popularidad + 8, 0, 100);

                ReproducirSonido(sonidoTitulo);

                MostrarEvento(
                    "🇨🇴 ¡Fuiste convocado a la Selección Colombia!" +
                    sufijoLogro
                );
            }
            else
            {
                ReproducirSonido(sonidoGol);

                MostrarEvento(
                    "📅 Temporada finalizada: " +
                    golesTemporada + " goles y " +
                    asistenciasTemporada + " asistencias en " +
                    partidosTemporada + " partidos." +
                    sufijoLogro
                );
            }
        }


        // -----------------------------------------------------
        // ACTUALIZAR PANTALLA
        // -----------------------------------------------------

        ActualizarPantallaCarrera(
            posicionLiga,
            resultadoCopa,
            resultadoLibertadores
        );

        if (
            campeonLiga ||
            campeonCopa ||
            campeonLibertadores
        )
        {
            if (escudoCarreraImage != null)
            {
                StartCoroutine(
                    AnimarPunch(
                        escudoCarreraImage.rectTransform,
                        1.25f,
                        0.35f
                    )
                );
            }
        }
    }


    // =========================================================
    // 14.3 CLUB GRANDE Y LOGROS
    // =========================================================

    private bool EsClubGrande()
    {
        return
            clubActual != null &&
            ClubesGrandes.Contains(clubActual.nombre);
    }


    private string VerificarLogros()
    {
        if (!logro50Goles && totalGoles >= 50)
        {
            logro50Goles = true;

            return "🏅 Logro desbloqueado: 50 goles en la carrera.";
        }

        if (!logro100Goles && totalGoles >= 100)
        {
            logro100Goles = true;

            return "🏅 Logro desbloqueado: Centenario de goles (100).";
        }

        if (!logro200Goles && totalGoles >= 200)
        {
            logro200Goles = true;

            return "🏅 Logro desbloqueado: Ídolo goleador (200 goles).";
        }

        if (
            !logroPrimerTitulo &&
            (titulosLiga + titulosCopa + titulosLibertadores) >= 1
        )
        {
            logroPrimerTitulo = true;

            return "🏅 Logro desbloqueado: Primer título de tu carrera.";
        }

        if (!logroTricampeon && titulosLiga >= 3)
        {
            logroTricampeon = true;

            return "🏅 Logro desbloqueado: Tricampeón de la Liga Colombiana.";
        }

        if (!logroPenalista && penalesAnotados >= 5)
        {
            logroPenalista = true;

            return "🏅 Logro desbloqueado: Ejecutor de penales (5 anotados).";
        }

        return null;
    }


    // =========================================================
    // 15. RESULTADO COPA
    // =========================================================

    private string GenerarResultadoCopa(
        bool campeon
    )
    {
        if (campeon)
        {
            return "CAMPEÓN";
        }

        float rendimiento =
            stats.Overall +
            golesTemporada * 1.5f +
            asistenciasTemporada;

        float ajuste =
            Mathf.Clamp(
                rendimiento / 120f,
                0.1f,
                0.9f
            );

        float ronda =
            Random.value;

        if (ronda < 0.10f * ajuste)
            return "SUBCAMPEÓN";

        if (ronda < 0.28f * ajuste)
            return "SEMIFINAL";

        if (ronda < 0.55f * ajuste)
            return "CUARTOS";

        if (ronda < 0.80f * ajuste)
            return "OCTAVOS";

        return "FASE DE GRUPOS";
    }


    // =========================================================
    // 16. RESULTADO LIBERTADORES
    // =========================================================

    private string GenerarResultadoLibertadores(
        bool campeon
    )
    {
        if (campeon)
        {
            return "CAMPEÓN";
        }

        float rendimiento =
            stats.Overall +
            golesTemporada * 1.5f +
            asistenciasTemporada;

        float ajuste =
            Mathf.Clamp(
                rendimiento / 120f,
                0.1f,
                0.9f
            );

        float ronda =
            Random.value;

        if (ronda < 0.08f * ajuste)
            return "SUBCAMPEÓN";

        if (ronda < 0.22f * ajuste)
            return "SEMIFINAL";

        if (ronda < 0.45f * ajuste)
            return "CUARTOS";

        if (ronda < 0.70f * ajuste)
            return "OCTAVOS";

        return "FASE DE GRUPOS";
    }


    // =========================================================
    // 17. ACTUALIZAR PANTALLA CARRERA
    // =========================================================

    private void ActualizarPantallaCarrera()
    {
        if (nombreJugadorText != null)
        {
            nombreJugadorText.text =
                playerName;
        }

        if (edadText != null)
        {
            edadText.text =
                age.ToString();
        }

        if (ritmoText != null)
        {
            ritmoText.text =
                stats.ritmo.ToString();
        }

        if (tiroText != null)
        {
            tiroText.text =
                stats.tiro.ToString();
        }

        if (paseText != null)
        {
            paseText.text =
                stats.pase.ToString();
        }

        if (defensaText != null)
        {
            defensaText.text =
                stats.defensa.ToString();
        }

        if (fisicoText != null)
        {
            fisicoText.text =
                stats.fisico.ToString();
        }

        if (mediaText != null)
        {
            mediaText.text =
                stats.Overall.ToString();
        }

        if (partidosText != null)
        {
            partidosText.text =
                partidosTemporada.ToString();
        }

        if (golesText != null)
        {
            golesText.text =
                golesTemporada.ToString();
        }

        if (asistenciasText != null)
        {
            asistenciasText.text =
                asistenciasTemporada.ToString();
        }

        if (partidosTotalesText != null)
        {
            partidosTotalesText.text =
                totalPartidos.ToString();
        }

        if (golesTotalesText != null)
        {
            golesTotalesText.text =
                totalGoles.ToString();
        }

        if (asistenciasTotalesText != null)
        {
            asistenciasTotalesText.text =
                totalAsistencias.ToString();
        }

        if (
            escudoCarreraImage != null &&
            clubActual != null
        )
        {
            escudoCarreraImage.sprite =
                clubActual.escudo;
        }
    }


    private void ActualizarPantallaCarrera(
        int posicionLiga,
        string resultadoCopa,
        string resultadoLibertadores
    )
    {
        ActualizarPantallaCarrera();

        if (ligaResultadoText != null)
        {
            ligaResultadoText.text =
                posicionLiga.ToString();
        }

        if (copaResultadoText != null)
        {
            copaResultadoText.text =
                resultadoCopa;
        }

        if (libertadoresResultadoText != null)
        {
            libertadoresResultadoText.text =
                resultadoLibertadores;
        }
    }


    // =========================================================
    // 18. ABRIR MERCADO
    // =========================================================

    private void AbrirMercado()
    {
        if (retirado)
        {
            MostrarPantallaInicio();

            return;
        }

        GenerarMercado();

        MostrarPantallaMercado();
    }


    // =========================================================
    // 19. GENERAR MERCADO
    // =========================================================

    private void GenerarMercado()
    {
        if (
            clubes == null ||
            clubes.Count == 0
        )
        {
            return;
        }


        // -----------------------------------------------------
        // PRIMERA OPCION = EQUIPO ACTUAL
        // -----------------------------------------------------

        clubesMercado[0] =
            clubActual;

        List<ClubData> disponibles =
            new List<ClubData>();

        foreach (ClubData club in clubes)
        {
            if (
                club != null &&
                club != clubActual
            )
            {
                disponibles.Add(club);
            }
        }


        // -----------------------------------------------------
        // MEZCLAR EQUIPOS
        // -----------------------------------------------------

        for (
            int i = 0;
            i < disponibles.Count;
            i++
        )
        {
            int randomIndex =
                Random.Range(
                    i,
                    disponibles.Count
                );

            ClubData temporal =
                disponibles[i];

            disponibles[i] =
                disponibles[randomIndex];

            disponibles[randomIndex] =
                temporal;
        }


        // -----------------------------------------------------
        // COMPLETAR 4 OPCIONES
        // -----------------------------------------------------

        for (
            int i = 1;
            i < 4;
            i++
        )
        {
            if (
                i - 1 <
                disponibles.Count
            )
            {
                clubesMercado[i] =
                    disponibles[i - 1];
            }
            else
            {
                clubesMercado[i] =
                    clubActual;
            }
        }


        // -----------------------------------------------------
        // MOSTRAR LAS 4 OPCIONES
        // -----------------------------------------------------

        for (
            int i = 0;
            i < 4;
            i++
        )
        {
            ClubData club =
                clubesMercado[i];


            // -------------------------------------------------
            // ESCUDO
            // -------------------------------------------------

            if (
                escudosMercado != null &&
                i < escudosMercado.Length &&
                escudosMercado[i] != null
            )
            {
                escudosMercado[i].sprite =
                    club != null
                        ? club.escudo
                        : null;
            }


            // -------------------------------------------------
            // NOMBRE
            // -------------------------------------------------

            if (
                nombresMercado != null &&
                i < nombresMercado.Length &&
                nombresMercado[i] != null
            )
            {
                nombresMercado[i].text =
                    club != null
                        ? club.nombre
                        : "Sin equipo";
            }


            // -------------------------------------------------
            // SALARIO
            // -------------------------------------------------

            if (
                salariosMercado != null &&
                i < salariosMercado.Length &&
                salariosMercado[i] != null
            )
            {
                int salario =
                    CalcularSalario(club);

                if (i == 0)
                {
                    salario =
                        Mathf.RoundToInt(
                            salario * 0.90f
                        );
                }

                salariosMercado[i].text =
                    "$" +
                    salario.ToString("N0") +
                    " / año";
            }
        }
    }


    // =========================================================
    // 20. CALCULAR SALARIO
    // =========================================================

    private int CalcularSalario(
        ClubData clubOfertante
    )
    {
        float valorBase =
            stats.Overall *
            18000f;

        valorBase +=
            partidosTemporada *
            3500f;

        valorBase +=
            golesTemporada *
            12000f;

        valorBase +=
            asistenciasTemporada *
            9000f;

        float penalizacionEdad = 1f;

        if (age <= 23)
        {
            penalizacionEdad = 1f;
        }
        else if (age <= 27)
        {
            penalizacionEdad = 0.95f;
        }
        else if (age <= 30)
        {
            penalizacionEdad = 0.85f;
        }
        else if (age <= 33)
        {
            penalizacionEdad = 0.70f;
        }
        else
        {
            penalizacionEdad = 0.50f;
        }

        valorBase *=
            penalizacionEdad;

        if (
            clubOfertante != null &&
            ClubesGrandes.Contains(clubOfertante.nombre)
        )
        {
            valorBase *= 1.25f;
        }

        valorBase *=
            Random.Range(
                0.85f,
                1.20f
            );

        return Mathf.Max(
            10000,
            Mathf.RoundToInt(
                valorBase
            )
        );
    }


    // =========================================================
    // 21. ELEGIR EQUIPO DEL MERCADO
    // =========================================================

    private void ElegirEquipoMercado(
        int indice
    )
    {
        if (
            indice < 0 ||
            indice >= clubesMercado.Length
        )
        {
            return;
        }

        if (
            clubesMercado[indice] == null
        )
        {
            return;
        }

        clubActual =
            clubesMercado[indice];

        GenerarOpcionesPretemporada();

        MostrarPantallaPretemporada();
    }


    // =========================================================
    // 22. GENERAR OPCIONES DE PRETEMPORADA
    // =========================================================

    private void GenerarOpcionesPretemporada()
    {
        // -----------------------------------------------------
        // ASEGURAR ARRAYS
        // -----------------------------------------------------

        if (
            atributosPretemporada == null ||
            atributosPretemporada.Length != 4
        )
        {
            atributosPretemporada =
                new int[4];
        }

        if (
            valoresMejoraPretemporada == null ||
            valoresMejoraPretemporada.Length != 4
        )
        {
            valoresMejoraPretemporada =
                new int[4];
        }


        // -----------------------------------------------------
        // LIMPIAR
        // -----------------------------------------------------

        for (int i = 0; i < 4; i++)
        {
            atributosPretemporada[i] = -1;
            valoresMejoraPretemporada[i] = 0;
        }


        // -----------------------------------------------------
        // ESTADISTICAS DISPONIBLES
        // -----------------------------------------------------

        List<int> estadisticasDisponibles =
            new List<int>
            {
                0, // Ritmo
                1, // Tiro
                2, // Pase
                3, // Defensa
                4  // Físico
            };


        // -----------------------------------------------------
        // MEZCLAR
        // -----------------------------------------------------

        for (
            int i = 0;
            i < estadisticasDisponibles.Count;
            i++
        )
        {
            int randomIndex =
                Random.Range(
                    i,
                    estadisticasDisponibles.Count
                );

            int temporal =
                estadisticasDisponibles[i];

            estadisticasDisponibles[i] =
                estadisticasDisponibles[randomIndex];

            estadisticasDisponibles[randomIndex] =
                temporal;
        }


        // -----------------------------------------------------
        // CREAR 4 OPCIONES
        // -----------------------------------------------------

        for (int i = 0; i < 4; i++)
        {
            atributosPretemporada[i] =
                estadisticasDisponibles[i];

            valoresMejoraPretemporada[i] =
                Random.Range(1, 6);
        }


        // -----------------------------------------------------
        // OPCION DE DESCANSO (a veces reemplaza la última opción)
        // -----------------------------------------------------

        if (age >= 28 && Random.value < 0.35f)
        {
            atributosPretemporada[3] = -2;
            valoresMejoraPretemporada[3] = Random.Range(2, 4);
        }


        // -----------------------------------------------------
        // MOSTRAR EN UNITY
        // -----------------------------------------------------

        for (int i = 0; i < 4; i++)
        {
            int atributo =
                atributosPretemporada[i];

            int mejora =
                valoresMejoraPretemporada[i];


            // -------------------------------------------------
            // NOMBRE ESTADISTICA
            // -------------------------------------------------

            if (
                estadisticasPretemporada != null &&
                i < estadisticasPretemporada.Length &&
                estadisticasPretemporada[i] != null
            )
            {
                estadisticasPretemporada[i].text =
                    ObtenerNombreEstadistica(
                        atributo
                    );
            }


            // -------------------------------------------------
            // MEJORA
            // -------------------------------------------------

            if (
                mejorasPretemporada != null &&
                i < mejorasPretemporada.Length &&
                mejorasPretemporada[i] != null
            )
            {
                mejorasPretemporada[i].text =
                    atributo == -2
                        ? "RECUPERA FÍSICO Y RITMO"
                        : "+" + mejora.ToString();
            }
        }


        // -----------------------------------------------------
        // EDAD
        // -----------------------------------------------------

        if (pretemporadaTituloText != null)
        {
            pretemporadaTituloText.text =
                age +
                " AÑOS";
        }


        // -----------------------------------------------------
        // MEDIA
        // -----------------------------------------------------

        if (pretemporadaMediaText != null)
        {
            pretemporadaMediaText.text =
                stats.Overall.ToString();
        }
    }


    // =========================================================
    // 23. NOMBRE DE ESTADISTICA
    // =========================================================

    private string ObtenerNombreEstadistica(
        int atributo
    )
    {
        switch (atributo)
        {
            case 0:
                return "RITMO";

            case 1:
                return "TIRO";

            case 2:
                return "PASE";

            case 3:
                return "DEFENSA";

            case 4:
                return "FÍSICO";

            case -2:
                return "DESCANSO";
        }

        return "";
    }


    private TMP_Text ObtenerTextoEstadistica(
        int atributo
    )
    {
        switch (atributo)
        {
            case 0:
                return ritmoText;

            case 1:
                return tiroText;

            case 2:
                return paseText;

            case 3:
                return defensaText;

            case 4:
                return fisicoText;
        }

        return null;
    }


    // =========================================================
    // 24. ELEGIR ENTRENAMIENTO
    // =========================================================

    private void ElegirEntrenamiento(
        int indice
    )
    {
        if (
            indice < 0 ||
            indice >= 4
        )
        {
            return;
        }

        if (
            atributosPretemporada == null ||
            valoresMejoraPretemporada == null
        )
        {
            return;
        }


        int atributo =
            atributosPretemporada[indice];

        int mejora =
            valoresMejoraPretemporada[indice];


        if (atributo < 0)
        {
            return;
        }


        // -----------------------------------------------------
        // APLICAR MEJORA
        // -----------------------------------------------------

        switch (atributo)
        {
            case 0:

                stats.ritmo =
                    Mathf.Clamp(
                        stats.ritmo + mejora,
                        1,
                        99
                    );

                break;


            case 1:

                stats.tiro =
                    Mathf.Clamp(
                        stats.tiro + mejora,
                        1,
                        99
                    );

                break;


            case 2:

                stats.pase =
                    Mathf.Clamp(
                        stats.pase + mejora,
                        1,
                        99
                    );

                break;


            case 3:

                stats.defensa =
                    Mathf.Clamp(
                        stats.defensa + mejora,
                        1,
                        99
                    );

                break;


            case 4:

                stats.fisico =
                    Mathf.Clamp(
                        stats.fisico + mejora,
                        1,
                        99
                    );

                break;


            case -2:

                stats.fisico =
                    Mathf.Clamp(
                        stats.fisico + mejora,
                        1,
                        99
                    );

                stats.ritmo =
                    Mathf.Clamp(
                        stats.ritmo + Mathf.Max(1, mejora - 1),
                        1,
                        99
                    );

                break;
        }


        TMP_Text textoEstadisticaMejorada =
            ObtenerTextoEstadistica(atributo);

        if (textoEstadisticaMejorada != null)
        {
            StartCoroutine(
                AnimarPunch(
                    textoEstadisticaMejorada.rectTransform,
                    1.3f,
                    0.3f
                )
            );
        }


        Debug.Log(
            "Entrenamiento elegido: " +
            ObtenerNombreEstadistica(atributo) +
            " +" +
            mejora
        );


        // -----------------------------------------------------
        // SIGUIENTE AÑO
        // -----------------------------------------------------

        age++;

        ActualizarPantallaCarrera();

        MostrarPantallaCarrera();

        SimularTemporada();
    }


    // =========================================================
    // 25. CAMBIO DE PANTALLAS
    // =========================================================

    private void OcultarTodasLasPantallas()
    {
        if (panelInicio != null)
        {
            panelInicio.SetActive(false);
        }

        if (panelCarrera != null)
        {
            panelCarrera.SetActive(false);
        }

        if (panelMercado != null)
        {
            panelMercado.SetActive(false);
        }

        if (panelPretemporada != null)
        {
            panelPretemporada.SetActive(false);
        }
    }


    private void MostrarPantallaInicio()
    {
        OcultarTodasLasPantallas();

        if (panelInicio != null)
        {
            panelInicio.SetActive(true);

            StartCoroutine(FadeInPanel(panelInicio));
        }
    }


    private void MostrarPantallaCarrera()
    {
        OcultarTodasLasPantallas();

        if (panelCarrera != null)
        {
            panelCarrera.SetActive(true);

            StartCoroutine(FadeInPanel(panelCarrera));
        }
    }


    private void MostrarPantallaMercado()
    {
        OcultarTodasLasPantallas();

        if (panelMercado != null)
        {
            panelMercado.SetActive(true);

            StartCoroutine(FadeInPanel(panelMercado));
        }
    }


    private void MostrarPantallaPretemporada()
    {
        OcultarTodasLasPantallas();

        if (panelPretemporada != null)
        {
            panelPretemporada.SetActive(true);

            StartCoroutine(FadeInPanel(panelPretemporada));
        }
    }


    // =========================================================
    // 26. SONIDO
    // =========================================================

    private void ReproducirSonido(
        AudioClip clip,
        float volumen = 1f
    )
    {
        if (
            audioSource != null &&
            clip != null
        )
        {
            audioSource.PlayOneShot(clip, volumen);
        }
    }


    // =========================================================
    // 27. NOTIFICACIONES DE EVENTOS
    // =========================================================

    public void MostrarEvento(
        string mensaje,
        float duracionVisible = 3f
    )
    {
        if (
            eventoPanel == null ||
            eventoTextoUI == null
        )
        {
            Debug.Log("[Evento] " + mensaje);

            return;
        }

        if (eventoCoroutineActual != null)
        {
            StopCoroutine(eventoCoroutineActual);
        }

        eventoCoroutineActual =
            StartCoroutine(
                MostrarEventoCoroutine(
                    mensaje,
                    duracionVisible
                )
            );
    }


    private IEnumerator MostrarEventoCoroutine(
        string mensaje,
        float duracionVisible
    )
    {
        eventoTextoUI.text = mensaje;

        CanvasGroup grupo =
            ObtenerCanvasGroup(eventoPanel);

        eventoPanel.SetActive(true);

        float duracionFade = 0.3f;

        float t = 0f;

        while (t < duracionFade)
        {
            t += Time.deltaTime;

            grupo.alpha =
                Mathf.Clamp01(t / duracionFade);

            yield return null;
        }

        grupo.alpha = 1f;

        yield return new WaitForSeconds(duracionVisible);

        t = 0f;

        while (t < duracionFade)
        {
            t += Time.deltaTime;

            grupo.alpha =
                1f - Mathf.Clamp01(t / duracionFade);

            yield return null;
        }

        grupo.alpha = 0f;

        eventoPanel.SetActive(false);
    }


    // =========================================================
    // 28. ANIMACIONES (JUICE)
    // =========================================================

    private CanvasGroup ObtenerCanvasGroup(
        GameObject panel
    )
    {
        if (panel == null)
        {
            return null;
        }

        CanvasGroup grupo =
            panel.GetComponent<CanvasGroup>();

        if (grupo == null)
        {
            grupo =
                panel.AddComponent<CanvasGroup>();
        }

        return grupo;
    }


    private IEnumerator FadeInPanel(
        GameObject panel,
        float duracion = 0.3f
    )
    {
        CanvasGroup grupo =
            ObtenerCanvasGroup(panel);

        if (grupo == null)
        {
            yield break;
        }

        grupo.alpha = 0f;

        float t = 0f;

        while (t < duracion)
        {
            t += Time.deltaTime;

            grupo.alpha =
                Mathf.Clamp01(t / duracion);

            yield return null;
        }

        grupo.alpha = 1f;
    }


    private IEnumerator AnimarPunch(
        RectTransform rt,
        float escalaMax = 1.15f,
        float duracion = 0.25f
    )
    {
        if (rt == null)
        {
            yield break;
        }

        Vector3 escalaOriginal = Vector3.one;

        float mitad = duracion / 2f;

        float t = 0f;

        while (t < mitad)
        {
            t += Time.deltaTime;

            rt.localScale =
                Vector3.Lerp(
                    escalaOriginal,
                    escalaOriginal * escalaMax,
                    t / mitad
                );

            yield return null;
        }

        t = 0f;

        while (t < mitad)
        {
            t += Time.deltaTime;

            rt.localScale =
                Vector3.Lerp(
                    escalaOriginal * escalaMax,
                    escalaOriginal,
                    t / mitad
                );

            yield return null;
        }

        rt.localScale = escalaOriginal;
    }


    // =========================================================
    // 29. CREACION AUTOMATICA DE UI INMERSIVA (EN TIEMPO REAL)
    // =========================================================
    //
    // Si el panel de eventos, el de decisiones, el titulo/media
    // de pretemporada o el AudioSource no fueron conectados a
    // mano en el Inspector, el juego los crea solo al arrancar.
    // Así todas las funciones nuevas quedan activas sin tener
    // que tocar nada en el editor de Unity.

    private void AsegurarUIInmersiva()
    {
        if (
            (pretemporadaTituloText == null || pretemporadaMediaText == null) &&
            panelPretemporada != null
        )
        {
            CrearHeaderPretemporadaRuntime();
        }

        if (eventoPanel == null && panelCarrera != null)
        {
            CrearEventoPanelRuntime();
        }

        if (decisionPanel == null && panelCarrera != null)
        {
            CrearDecisionPanelRuntime();
        }

        if (
            (
                precisionPanel == null ||
                precisionCursor == null ||
                precisionBarraFondo == null ||
                precisionBotonAccion == null
            ) &&
            panelCarrera != null
        )
        {
            CrearPrecisionPanelRuntime();
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            audioSource.playOnAwake = false;
        }
    }


    private TMP_FontAsset ObtenerFuenteDelJuego()
    {
        if (nombreJugadorText != null)
        {
            return nombreJugadorText.font;
        }

        if (ligaResultadoText != null)
        {
            return ligaResultadoText.font;
        }

        return null;
    }


    private GameObject CrearTextoTMP(
        Transform padre,
        string nombreObjeto,
        string textoInicial,
        float fontSizeMax,
        Vector2 posicion,
        Vector2 tamano,
        out TMP_Text componente
    )
    {
        GameObject go = new GameObject(nombreObjeto, typeof(RectTransform));
        go.transform.SetParent(padre, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tamano;
        rt.anchoredPosition = posicion;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = textoInicial;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.enableWordWrapping = true;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = Mathf.Max(10f, fontSizeMax * 0.4f);
        tmp.fontSizeMax = fontSizeMax;
        tmp.overflowMode = TextOverflowModes.Truncate;

        TMP_FontAsset fuente = ObtenerFuenteDelJuego();

        if (fuente != null)
        {
            tmp.font = fuente;
        }

        componente = tmp;

        return go;
    }


    private void CrearHeaderPretemporadaRuntime()
    {
        GameObject contenedor = new GameObject("HeaderPretemporada", typeof(RectTransform));
        contenedor.transform.SetParent(panelPretemporada.transform, false);

        RectTransform rt = contenedor.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1150, 130);
        rt.anchoredPosition = new Vector2(0, 360);

        CrearTextoTMP(
            contenedor.transform,
            "Titulo",
            age + " AÑOS",
            40,
            new Vector2(0, 32),
            new Vector2(1150, 55),
            out TMP_Text titulo
        );

        CrearTextoTMP(
            contenedor.transform,
            "Media",
            "MEDIA " + stats.Overall,
            28,
            new Vector2(0, -28),
            new Vector2(1150, 45),
            out TMP_Text media
        );

        if (pretemporadaTituloText == null)
        {
            pretemporadaTituloText = titulo;
        }

        if (pretemporadaMediaText == null)
        {
            pretemporadaMediaText = media;
        }
    }


    private void CrearEventoPanelRuntime()
    {
        GameObject panel = new GameObject("EventoPanel", typeof(RectTransform));
        panel.transform.SetParent(panelCarrera.transform, false);

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(1000, 100);
        rt.anchoredPosition = new Vector2(0, -20);

        Image fondo = panel.AddComponent<Image>();
        fondo.color = new Color(0f, 0f, 0f, 0.95f);

        CanvasGroup grupo = panel.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        CrearTextoTMP(
            panel.transform,
            "EventoTexto",
            "",
            30,
            Vector2.zero,
            new Vector2(940, 90),
            out TMP_Text texto
        );

        panel.SetActive(false);

        eventoPanel = panel;
        eventoTextoUI = texto;
    }


    private GameObject CrearFondoBloqueante(
        string nombre
    )
    {
        Transform raizCanvas =
            panelCarrera.transform.parent != null
                ? panelCarrera.transform.parent
                : panelCarrera.transform;

        GameObject backdrop = new GameObject(nombre, typeof(RectTransform));
        backdrop.transform.SetParent(raizCanvas, false);

        RectTransform rt = backdrop.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;

        Image scrim = backdrop.AddComponent<Image>();
        scrim.color = new Color(0f, 0f, 0f, 0.6f);

        CanvasGroup grupo = backdrop.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;

        return backdrop;
    }


    private void CrearDecisionPanelRuntime()
    {
        GameObject backdrop = CrearFondoBloqueante("DecisionPanel");

        GameObject caja = new GameObject("Caja", typeof(RectTransform));
        caja.transform.SetParent(backdrop.transform, false);

        RectTransform cajaRt = caja.GetComponent<RectTransform>();
        cajaRt.anchorMin = new Vector2(0.5f, 0.5f);
        cajaRt.anchorMax = new Vector2(0.5f, 0.5f);
        cajaRt.pivot = new Vector2(0.5f, 0.5f);
        cajaRt.sizeDelta = new Vector2(900, 380);
        cajaRt.anchoredPosition = Vector2.zero;

        Image cajaFondo = caja.AddComponent<Image>();
        cajaFondo.color = new Color(0.05f, 0.05f, 0.05f, 0.95f);

        CrearTextoTMP(
            caja.transform,
            "Pregunta",
            "¿Qué decides hacer?",
            32,
            new Vector2(0, 110),
            new Vector2(820, 160),
            out TMP_Text pregunta
        );

        Button botonA = CrearBotonRuntime(
            caja.transform,
            "BotonA",
            "OPCION A",
            new Vector2(0, -60),
            new Vector2(760, 90),
            out TMP_Text labelA
        );

        Button botonB = CrearBotonRuntime(
            caja.transform,
            "BotonB",
            "OPCION B",
            new Vector2(0, -160),
            new Vector2(760, 90),
            out TMP_Text labelB
        );

        backdrop.SetActive(false);

        decisionPanel = backdrop;
        decisionTextoUI = pregunta;
        decisionBotonA = botonA;
        decisionBotonALabel = labelA;
        decisionBotonB = botonB;
        decisionBotonBLabel = labelB;
    }


    private void CrearPrecisionPanelRuntime()
    {
        GameObject backdrop = CrearFondoBloqueante("PrecisionPanel");

        GameObject caja = new GameObject("Caja", typeof(RectTransform));
        caja.transform.SetParent(backdrop.transform, false);

        RectTransform cajaRt = caja.GetComponent<RectTransform>();
        cajaRt.anchorMin = new Vector2(0.5f, 0.5f);
        cajaRt.anchorMax = new Vector2(0.5f, 0.5f);
        cajaRt.pivot = new Vector2(0.5f, 0.5f);
        cajaRt.sizeDelta = new Vector2(1000, 400);
        cajaRt.anchoredPosition = Vector2.zero;

        Image cajaFondo = caja.AddComponent<Image>();
        cajaFondo.color = new Color(0.02f, 0.15f, 0.02f, 0.97f);

        CrearTextoTMP(
            caja.transform,
            "Titulo",
            "🎯 ¡PENAL A TU FAVOR!",
            32,
            new Vector2(0, 130),
            new Vector2(900, 130),
            out TMP_Text titulo
        );


        // -----------------------------------------------------
        // BARRA DE PRECISION
        // -----------------------------------------------------

        GameObject barraGO = new GameObject("BarraFondo", typeof(RectTransform));
        barraGO.transform.SetParent(caja.transform, false);

        RectTransform barraRt = barraGO.GetComponent<RectTransform>();
        barraRt.anchorMin = new Vector2(0.5f, 0.5f);
        barraRt.anchorMax = new Vector2(0.5f, 0.5f);
        barraRt.pivot = new Vector2(0.5f, 0.5f);
        barraRt.sizeDelta = new Vector2(800, 60);
        barraRt.anchoredPosition = new Vector2(0, -30);

        Image barraFondoImg = barraGO.AddComponent<Image>();
        barraFondoImg.color = new Color(1f, 1f, 1f, 0.15f);


        // -----------------------------------------------------
        // ZONA BUENA (referencia visual, en el centro)
        // -----------------------------------------------------

        GameObject zonaGO = new GameObject("ZonaBuena", typeof(RectTransform));
        zonaGO.transform.SetParent(barraGO.transform, false);

        RectTransform zonaRt = zonaGO.GetComponent<RectTransform>();
        zonaRt.anchorMin = new Vector2(0.5f, 0.5f);
        zonaRt.anchorMax = new Vector2(0.5f, 0.5f);
        zonaRt.pivot = new Vector2(0.5f, 0.5f);
        zonaRt.sizeDelta = new Vector2(320, 60);
        zonaRt.anchoredPosition = Vector2.zero;

        Image zonaImg = zonaGO.AddComponent<Image>();
        zonaImg.color = new Color(0.3f, 0.9f, 0.3f, 0.55f);


        // -----------------------------------------------------
        // CURSOR (se mueve solo)
        // -----------------------------------------------------

        GameObject cursorGO = new GameObject("Cursor", typeof(RectTransform));
        cursorGO.transform.SetParent(barraGO.transform, false);

        RectTransform cursorRt = cursorGO.GetComponent<RectTransform>();
        cursorRt.anchorMin = new Vector2(0.5f, 0.5f);
        cursorRt.anchorMax = new Vector2(0.5f, 0.5f);
        cursorRt.pivot = new Vector2(0.5f, 0.5f);
        cursorRt.sizeDelta = new Vector2(14, 90);
        cursorRt.anchoredPosition = Vector2.zero;

        Image cursorImg = cursorGO.AddComponent<Image>();
        cursorImg.color = Color.yellow;


        // -----------------------------------------------------
        // BOTON DE ACCION
        // -----------------------------------------------------

        Button botonAccion = CrearBotonRuntime(
            caja.transform,
            "BotonAccion",
            "¡DISPARAR!",
            new Vector2(0, -140),
            new Vector2(360, 90),
            out TMP_Text labelBoton
        );

        backdrop.SetActive(false);

        precisionPanel = backdrop;
        precisionTituloUI = titulo;
        precisionBarraFondo = barraRt;
        precisionCursor = cursorRt;
        precisionBotonAccion = botonAccion;
        precisionBotonAccionLabel = labelBoton;
    }


    private Button CrearBotonRuntime(
        Transform padre,
        string nombreObjeto,
        string textoInicial,
        Vector2 posicion,
        Vector2 tamano,
        out TMP_Text label
    )
    {
        GameObject go = new GameObject(nombreObjeto, typeof(RectTransform));
        go.transform.SetParent(padre, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = tamano;
        rt.anchoredPosition = posicion;

        Image fondo = go.AddComponent<Image>();
        fondo.color = new Color(0.15f, 0.45f, 0.85f, 1f);

        Button boton = go.AddComponent<Button>();
        boton.targetGraphic = fondo;

        CrearTextoTMP(
            go.transform,
            "Texto",
            textoInicial,
            28,
            Vector2.zero,
            tamano,
            out label
        );

        return boton;
    }
}