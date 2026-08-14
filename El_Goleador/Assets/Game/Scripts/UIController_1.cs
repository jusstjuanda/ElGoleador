using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Conecta la UI al sistema basado en eventos del GameManager.
/// IMPORTANTE: nunca nos suscribimos a temporada/pretemporada en Start(),
/// porque esos objetos no existen todavia (son null hasta que el usuario
/// crea su DT y se llama GameManager.IniciarCarrera). En cambio, esperamos
/// el evento OnCarreraIniciada y AHI nos suscribimos.
/// </summary>
public class UIController : MonoBehaviour
{
    [Header("Referencias UI - Panel Crear DT")]
    public GameObject panelCrearDT;
    public TMP_InputField inputNombreDT;
    public TMP_Dropdown dropdownEquipo;
    public Button botonEmpezar;

    [Header("Referencias UI - Panel Partido")]
    public GameObject panelPartido;
    public TMP_Text textoResultado;
    public TMP_Text textoPrestigio;
    public Button botonSiguientePartido;

    [Header("Referencias UI - Panel Pretemporada")]
    public GameObject panelPretemporada;
    public Button[] botonesOpcionesEntrenamiento; // 4 botones
    public TMP_Text[] textosOpcionesEntrenamiento;

    private List<OpcionEntrenamiento> opcionesActuales;
    private List<Club> ligaParaDropdown;

    private void Start()
    {
        // Esto SI es seguro en Start: solo carga el JSON para llenar el
        // dropdown, no depende de que haya una carrera iniciada.
        ligaParaDropdown = LigaDataLoader.CargarLiga();
        LlenarDropdownEquipos();

        panelPartido.SetActive(false);
        panelPretemporada.SetActive(false);
        panelCrearDT.SetActive(true);

        botonEmpezar.onClick.AddListener(EmpezarCarrera);

        // Nos suscribimos UNA sola vez a este evento del GameManager.
        // Recien cuando se dispare, temporada/pretemporada van a existir.
        GameManager.Instancia.OnCarreraIniciada += SuscribirseAEventosDeCarrera;
    }

    private void LlenarDropdownEquipos()
    {
        dropdownEquipo.ClearOptions();
        List<string> nombres = new List<string>();
        foreach (Club club in ligaParaDropdown)
            nombres.Add(club.nombre);
        dropdownEquipo.AddOptions(nombres);
    }

    private void EmpezarCarrera()
    {
        string nombreDT = string.IsNullOrWhiteSpace(inputNombreDT.text) ? "DT" : inputNombreDT.text;
        string clubElegido = ligaParaDropdown[dropdownEquipo.value].nombre;

        GameManager.Instancia.IniciarCarrera(clubElegido, nombreDT);

        panelCrearDT.SetActive(false);
        panelPartido.SetActive(true);
    }

    /// <summary>
    /// Se llama una sola vez, justo despues de IniciarCarrera().
    /// Aca es seguro tocar GameManager.Instancia.temporada / .pretemporada.
    /// </summary>
    private void SuscribirseAEventosDeCarrera()
    {
        GameManager.Instancia.temporada.OnPartidoSimulado += MostrarResultado;
        GameManager.Instancia.temporada.OnTemporadaFinalizada += MostrarFinTemporada;
        GameManager.Instancia.pretemporada.OnOpcionesGeneradas += MostrarOpcionesEntrenamiento;

        botonSiguientePartido.onClick.RemoveAllListeners();
        botonSiguientePartido.onClick.AddListener(() =>
        {
            GameManager.Instancia.temporada.SimularSiguienteJornada();
        });

        textoPrestigio.text = $"Prestigio: {GameManager.Instancia.dt.prestigio}";
        textoResultado.text = "Presiona 'Siguiente partido' para arrancar la temporada.";
    }

    private void MostrarResultado(ResultadoPartido resultado, Club local, Club visitante)
    {
        textoResultado.text = resultado.golesDetalle;
        textoPrestigio.text = $"Prestigio: {GameManager.Instancia.dt.prestigio}";
    }

    private void MostrarFinTemporada()
    {
        textoResultado.text = "Temporada finalizada.";
    }

    private void MostrarOpcionesEntrenamiento(List<OpcionEntrenamiento> opciones)
    {
        opcionesActuales = opciones;
        panelPretemporada.SetActive(true);

        for (int i = 0; i < botonesOpcionesEntrenamiento.Length && i < opciones.Count; i++)
        {
            int indice = i; // captura local para el closure del boton
            textosOpcionesEntrenamiento[i].text = $"{opciones[i].titulo}\n{opciones[i].descripcion}";

            botonesOpcionesEntrenamiento[i].onClick.RemoveAllListeners();
            botonesOpcionesEntrenamiento[i].onClick.AddListener(() =>
            {
                GameManager.Instancia.pretemporada.AplicarEntrenamiento(
                    GameManager.Instancia.clubDelJugador,
                    opcionesActuales[indice]
                );
                panelPretemporada.SetActive(false);
            });
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instancia == null) return;

        GameManager.Instancia.OnCarreraIniciada -= SuscribirseAEventosDeCarrera;

        if (GameManager.Instancia.temporada != null)
        {
            GameManager.Instancia.temporada.OnPartidoSimulado -= MostrarResultado;
            GameManager.Instancia.temporada.OnTemporadaFinalizada -= MostrarFinTemporada;
        }

        if (GameManager.Instancia.pretemporada != null)
        {
            GameManager.Instancia.pretemporada.OnOpcionesGeneradas -= MostrarOpcionesEntrenamiento;
        }
    }
}
