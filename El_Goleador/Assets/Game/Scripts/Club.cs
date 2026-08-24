using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Representa un club de la Liga BetPlay.
/// Coincide con la estructura del JSON generado (liga_betplay_jugadores.json).
/// </summary>
[System.Serializable]
public class Club
{
    public string nombre;
    public string ciudad;
    public string estadio;
    public string dt;
    public List<Jugador> jugadores = new List<Jugador>();

    // -----------------------------------------------------
    // Datos de gestion (no vienen del JSON, se inicializan en runtime)
    // -----------------------------------------------------
    [System.NonSerialized] public Sprite escudo;
    [System.NonSerialized] public int presupuesto = 2_000_000;
    [System.NonSerialized] public int puntosLiga = 0;
    [System.NonSerialized] public int partidosJugados = 0;
    [System.NonSerialized] public int golesFavor = 0;
    [System.NonSerialized] public int golesContra = 0;

    /// <summary>
    /// Overall del equipo = promedio de los 11 titulares (no suplentes).
    /// </summary>
    public int OverallTitulares
    {
        get
        {
            int suma = 0;
            int cantidad = 0;

            foreach (Jugador j in jugadores)
            {
                if (!j.suplente)
                {
                    suma += j.Overall;
                    cantidad++;
                }
            }

            return cantidad > 0 ? Mathf.RoundToInt((float)suma / cantidad) : 50;
        }
    }

    public List<Jugador> Titulares()
    {
        List<Jugador> lista = new List<Jugador>();
        foreach (Jugador j in jugadores)
            if (!j.suplente) lista.Add(j);
        return lista;
    }

    public List<Jugador> Suplentes()
    {
        List<Jugador> lista = new List<Jugador>();
        foreach (Jugador j in jugadores)
            if (j.suplente) lista.Add(j);
        return lista;
    }
}

/// <summary>
/// Wrapper necesario porque JsonUtility no puede deserializar
/// un array en la raiz del JSON directamente.
/// </summary>
[System.Serializable]
public class LigaData
{
    public string liga;
    public List<Club> equipos = new List<Club>();
}
