using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mejora que la pretemporada le puede dar al club: sube un atributo
/// promedio del plantel (equivalente a la mecanica vieja de "elegir 1 de 4
/// mejoras", pero ahora aplicada al equipo, no a un jugador que controlas).
/// </summary>
[System.Serializable]
public class OpcionEntrenamiento
{
    public string titulo;
    public string descripcion;
    public string atributoAfectado; // "ritmo", "tiro", "pase", "defensa", "fisico"
    public int cantidad;
}

/// <summary>
/// Genera las opciones de entrenamiento de pretemporada y las aplica
/// al plantel completo del club del jugador.
/// </summary>
public class Pretemporada
{
    public event Action<List<OpcionEntrenamiento>> OnOpcionesGeneradas;
    public event Action<OpcionEntrenamiento> OnEntrenamientoAplicado;

    private static readonly (string atributo, string titulo, string desc)[] plantillasOpciones = new[]
    {
        ("ritmo",    "Trabajo fisico intenso",   "El plantel mejora su ritmo de juego."),
        ("tiro",     "Sesiones de definicion",   "Los delanteros afinan la puntería."),
        ("pase",     "Circulacion de balon",     "El equipo mejora su juego asociado."),
        ("defensa",  "Trabajo defensivo",        "La linea defensiva se hace mas solida."),
        ("fisico",   "Preparacion fisica",       "El plantel llega mas fuerte a la temporada."),
    };

    /// <summary>
    /// Genera 4 opciones aleatorias de entrenamiento para que el usuario elija una.
    /// </summary>
    public List<OpcionEntrenamiento> GenerarOpciones()
    {
        List<OpcionEntrenamiento> opciones = new List<OpcionEntrenamiento>();
        List<int> indicesUsados = new List<int>();

        while (opciones.Count < 4)
        {
            int indice = UnityEngine.Random.Range(0, plantillasOpciones.Length);
            if (indicesUsados.Contains(indice)) continue;
            indicesUsados.Add(indice);

            var plantilla = plantillasOpciones[indice];
            opciones.Add(new OpcionEntrenamiento
            {
                titulo = plantilla.titulo,
                descripcion = plantilla.desc,
                atributoAfectado = plantilla.atributo,
                cantidad = UnityEngine.Random.Range(2, 6)
            });
        }

        OnOpcionesGeneradas?.Invoke(opciones);
        return opciones;
    }

    /// <summary>
    /// Aplica la opcion elegida por el usuario a todo el plantel titular.
    /// </summary>
    public void AplicarEntrenamiento(Club club, OpcionEntrenamiento opcion)
    {
        foreach (Jugador jugador in club.Titulares())
        {
            switch (opcion.atributoAfectado)
            {
                case "ritmo": jugador.ritmo += opcion.cantidad; break;
                case "tiro": jugador.tiro += opcion.cantidad; break;
                case "pase": jugador.pase += opcion.cantidad; break;
                case "defensa": jugador.defensa += opcion.cantidad; break;
                case "fisico": jugador.fisico += opcion.cantidad; break;
            }
        }

        OnEntrenamientoAplicado?.Invoke(opcion);
    }
}
