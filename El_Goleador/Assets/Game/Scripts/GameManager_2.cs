using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Punto de entrada del modo carrera de DT. Se encarga de:
/// - Cargar la liga (JSON)
/// - Guardar el estado del DT y su club
/// - Crear y avanzar el SimuladorTemporada
/// - Exponer eventos para que la UI reaccione, sin conocer nada de UI
///
/// La UI (otro script, ej. UIController.cs) se suscribe a los eventos
/// de este manager y de SimuladorTemporada / Pretemporada / MercadoFichajes.
/// Este archivo NO debe tener referencias a Button, TMP_Text, etc.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Configuracion")]
    public string nombreArchivoJson = "liga_betplay_jugadores";

    public List<Club> ligaCompleta;
    public Club clubDelJugador;
    public DirectorTecnico dt;
    public Presupuesto presupuesto;

    public SimuladorTemporada temporada;
    public Pretemporada pretemporada;
    public MercadoFichajes mercado;

    /// <summary>
    /// Se dispara justo cuando temporada/pretemporada/mercado ya fueron
    /// creados. La UI debe suscribirse a los eventos de esos subsistemas
    /// DENTRO del handler de este evento, nunca en su propio Start(),
    /// porque hasta que esto no se dispara esos objetos son null.
    /// </summary>
    public event System.Action OnCarreraIniciada;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Llamar esto al arrancar una carrera nueva, despues de que el usuario
    /// eligio con que club empezar.
    /// </summary>
    public void IniciarCarrera(string nombreClubElegido, string nombreDT)
    {
        ligaCompleta = LigaDataLoader.CargarLiga(nombreArchivoJson);

        if (ligaCompleta.Count == 0)
        {
            Debug.LogError("No se pudo iniciar la carrera: la liga esta vacia.");
            return;
        }

        clubDelJugador = LigaDataLoader.BuscarClub(ligaCompleta, nombreClubElegido);

        if (clubDelJugador == null)
        {
            Debug.LogError($"No se encontro el club '{nombreClubElegido}'.");
            return;
        }

        dt = new DirectorTecnico
        {
            nombre = nombreDT,
            clubActual = clubDelJugador.nombre
        };

        presupuesto = new Presupuesto(clubDelJugador.presupuesto);

        pretemporada = new Pretemporada();
        mercado = new MercadoFichajes();

        temporada = new SimuladorTemporada(ligaCompleta, clubDelJugador);
        temporada.OnPartidoSimulado += ManejarResultadoPartido;
        temporada.OnTemporadaFinalizada += ManejarFinTemporada;

        OnCarreraIniciada?.Invoke();
    }

    // -----------------------------------------------------
    // Reacciones internas del GameManager a los eventos
    // de sus subsistemas. La UI puede ADEMAS suscribirse
    // a los mismos eventos (SimuladorTemporada.OnPartidoSimulado, etc.)
    // -----------------------------------------------------
    private void ManejarResultadoPartido(ResultadoPartido resultado, Club local, Club visitante)
    {
        bool esLocal = local == clubDelJugador;
        bool gano = esLocal ? resultado.GanoLocal : resultado.GanoVisitante;
        bool empato = resultado.Empate;

        presupuesto.IngresoPorResultado(gano, empato);

        int cambioPrestigio = gano ? 2 : (empato ? 0 : -2);
        dt.SumarPrestigio(cambioPrestigio);
    }

    private void ManejarFinTemporada()
    {
        List<Club> tabla = temporada.ObtenerTablaPosiciones();

        if (tabla.Count > 0 && tabla[0] == clubDelJugador)
        {
            dt.RegistrarTitulo("Liga");
        }

        dt.aniosExperiencia++;
        dt.contratoAniosRestantes--;

        Debug.Log($"Temporada finalizada. Prestigio DT: {dt.prestigio}");
    }
}
