using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Oferta de fichaje: un jugador de otro club que se puede comprar,
/// o un jugador propio que otro club quiere comprarte.
/// </summary>
[System.Serializable]
public class OfertaFichaje
{
    public Jugador jugador;
    public Club clubOrigen;
    public int precio;
    public bool esCompra; // true = vos podes comprarlo | false = te lo quieren comprar
}

/// <summary>
/// Genera y resuelve ofertas de mercado. Reemplaza el mercado viejo
/// (que ofrecia CLUBES para tu jugador) por un mercado de JUGADORES
/// para el plantel que ahora dirigis.
/// </summary>
public class MercadoFichajes
{
    public event Action<List<OfertaFichaje>> OnOfertasGeneradas;
    public event Action<OfertaFichaje, bool> OnOfertaResuelta; // bool = aceptada

    /// <summary>
    /// Genera 4 ofertas de compra: jugadores de otros clubes que podrias fichar.
    /// </summary>
    public List<OfertaFichaje> GenerarOfertasCompra(List<Club> ligaCompleta, Club clubPropio)
    {
        List<OfertaFichaje> ofertas = new List<OfertaFichaje>();
        List<Club> otrosClubs = ligaCompleta.FindAll(c => c != clubPropio);

        int intentos = 0;
        while (ofertas.Count < 4 && intentos < 30)
        {
            intentos++;
            Club clubAleatorio = otrosClubs[UnityEngine.Random.Range(0, otrosClubs.Count)];
            if (clubAleatorio.jugadores.Count == 0) continue;

            Jugador jugadorAleatorio = clubAleatorio.jugadores[
                UnityEngine.Random.Range(0, clubAleatorio.jugadores.Count)];

            ofertas.Add(new OfertaFichaje
            {
                jugador = jugadorAleatorio,
                clubOrigen = clubAleatorio,
                precio = CalcularPrecio(jugadorAleatorio),
                esCompra = true
            });
        }

        OnOfertasGeneradas?.Invoke(ofertas);
        return ofertas;
    }

    private int CalcularPrecio(Jugador jugador)
    {
        int basePorOverall = jugador.Overall * 15_000;
        int factorEdad = jugador.edad < 24 ? 15_000 * (24 - jugador.edad) : 0;
        return basePorOverall + factorEdad;
    }

    /// <summary>
    /// Intenta comprar un jugador. Devuelve true si la operacion se completo.
    /// </summary>
    public bool ComprarJugador(OfertaFichaje oferta, Club clubPropio, Presupuesto presupuesto)
    {
        if (!presupuesto.Gastar(oferta.precio))
        {
            OnOfertaResuelta?.Invoke(oferta, false);
            return false;
        }

        oferta.clubOrigen.jugadores.Remove(oferta.jugador);
        oferta.jugador.suplente = true; // entra como suplente, el DT decide si lo titulariza
        clubPropio.jugadores.Add(oferta.jugador);

        OnOfertaResuelta?.Invoke(oferta, true);
        return true;
    }

    /// <summary>
    /// Vende un jugador propio, ingresando el dinero al presupuesto.
    /// </summary>
    public void VenderJugador(Jugador jugador, Club clubPropio, Presupuesto presupuesto)
    {
        int precio = CalcularPrecio(jugador);
        clubPropio.jugadores.Remove(jugador);
        presupuesto.Ingresar(precio);
    }
}
