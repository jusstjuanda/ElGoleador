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
        ConfigurarBotones();
        PrepararDropdownEquipos();
        MostrarPantallaInicio();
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
                IniciarCarrera
            );
        }


        // -----------------------------------------------------
        // MERCADO
        // -----------------------------------------------------

        if (irMercadoButton != null)
        {
            irMercadoButton.onClick.RemoveAllListeners();

            irMercadoButton.onClick.AddListener(
                AbrirMercado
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
                            () => ElegirEntrenamiento(indice)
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
                            () => ElegirEquipoMercado(indice)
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

        ActualizarPantallaCarrera();

        MostrarPantallaCarrera();

        SimularTemporada();
    }


    // =========================================================
    // 14. SIMULAR TEMPORADA
    // =========================================================

    private void SimularTemporada()
    {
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

        partidosTemporada =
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

        float probLiga =
            Mathf.Clamp(
                8f +
                stats.Overall * 0.35f +
                rendimientoTemporada * 0.20f,
                5f,
                65f
            );

        float probCopa =
            Mathf.Clamp(
                5f +
                stats.Overall * 0.28f +
                rendimientoTemporada * 0.18f,
                3f,
                55f
            );

        float probLibertadores =
            Mathf.Clamp(
                2f +
                stats.Overall * 0.18f +
                rendimientoTemporada * 0.12f,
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

        popularidad =
            Mathf.Clamp(
                popularidad +
                rendimientoPopularidad / 4,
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
        // ACTUALIZAR PANTALLA
        // -----------------------------------------------------

        ActualizarPantallaCarrera(
            posicionLiga,
            resultadoCopa,
            resultadoLibertadores
        );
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
                    CalcularSalario();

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

    private int CalcularSalario()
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
                    "+" +
                    mejora.ToString();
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
        }

        return "";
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
        }
    }


    private void MostrarPantallaCarrera()
    {
        OcultarTodasLasPantallas();

        if (panelCarrera != null)
        {
            panelCarrera.SetActive(true);
        }
    }


    private void MostrarPantallaMercado()
    {
        OcultarTodasLasPantallas();

        if (panelMercado != null)
        {
            panelMercado.SetActive(true);
        }
    }


    private void MostrarPantallaPretemporada()
    {
        OcultarTodasLasPantallas();

        if (panelPretemporada != null)
        {
            panelPretemporada.SetActive(true);
        }
    }
}