using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Se encarga de la temporada del club del DT: genera el calendario
/// contra los otros equipos de la liga y va avanzando jornada a jornada.
/// Dispara eventos para que la UI se entere de resultados, sin conocerla.
/// </summary>
public class SimuladorTemporada
{
    public List<Club> equiposLiga;
    public Club clubDelJugador;
    public int jornadaActual = 0;

    private List<Club> rivalesPendientes;

    // -----------------------------------------------------
    // EVENTOS (la UI se suscribe a esto, en vez de que este
    // archivo conozca botones ni textos)
    // -----------------------------------------------------
    public event Action<ResultadoPartido, Club, Club> OnPartidoSimulado;
    public event Action OnTemporadaFinalizada;

    public SimuladorTemporada(List<Club> equiposLiga, Club clubDelJugador)
    {
        this.equiposLiga = equiposLiga;
        this.clubDelJugador = clubDelJugador;

        rivalesPendientes = new List<Club>();
        foreach (Club c in equiposLiga)
        {
            if (c != clubDelJugador)
                rivalesPendientes.Add(c);
        }

        Barajar(rivalesPendientes);
    }

    /// <summary>
    /// Simula la siguiente jornada (un partido) del club del jugador.
    /// Llamar esto desde el boton "Siguiente partido" en la UI.
    /// </summary>
    public void SimularSiguienteJornada(int bonusTactico = 0)
    {
        if (rivalesPendientes.Count == 0)
        {
            OnTemporadaFinalizada?.Invoke();
            return;
        }

        Club rival = rivalesPendientes[0];
        rivalesPendientes.RemoveAt(0);

        bool esLocal = jornadaActual % 2 == 0;
        Club local = esLocal ? clubDelJugador : rival;
        Club visitante = esLocal ? rival : clubDelJugador;

        ResultadoPartido resultado = SimuladorPartido.Simular(local, visitante, esLocal ? bonusTactico : 0);

        ActualizarTabla(local, visitante, resultado);

        jornadaActual++;
        OnPartidoSimulado?.Invoke(resultado, local, visitante);

        if (rivalesPendientes.Count == 0)
            OnTemporadaFinalizada?.Invoke();
    }

    private void ActualizarTabla(Club local, Club visitante, ResultadoPartido resultado)
    {
        local.partidosJugados++;
        visitante.partidosJugados++;

        local.golesFavor += resultado.golesLocal;
        local.golesContra += resultado.golesVisitante;
        visitante.golesFavor += resultado.golesVisitante;
        visitante.golesContra += resultado.golesLocal;

        if (resultado.GanoLocal)
        {
            local.puntosLiga += 3;
        }
        else if (resultado.GanoVisitante)
        {
            visitante.puntosLiga += 3;
        }
        else
        {
            local.puntosLiga += 1;
            visitante.puntosLiga += 1;
        }
    }

    /// <summary>
    /// Devuelve la tabla de posiciones ordenada (puntos, luego diferencia de gol).
    /// </summary>
    public List<Club> ObtenerTablaPosiciones()
    {
        List<Club> tabla = new List<Club>(equiposLiga);
        tabla.Sort((a, b) =>
        {
            int diffA = a.golesFavor - a.golesContra;
            int diffB = b.golesFavor - b.golesContra;

            if (b.puntosLiga != a.puntosLiga)
                return b.puntosLiga - a.puntosLiga;
            return diffB - diffA;
        });
        return tabla;
    }

    private void Barajar(List<Club> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }
}
