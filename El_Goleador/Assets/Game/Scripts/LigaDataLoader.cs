using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Se encarga unicamente de leer liga_betplay_jugadores.json
/// y devolver la lista de clubes lista para usar.
/// No sabe nada de UI ni de simulacion: solo carga datos.
/// </summary>
public static class LigaDataLoader
{
    /// <summary>
    /// Carga el JSON desde Resources (ej: Assets/Resources/liga_betplay_jugadores.json,
    /// se referencia sin extension: "liga_betplay_jugadores").
    /// </summary>
    public static List<Club> CargarLiga(string nombreArchivoResources = "liga_betplay_jugadores")
    {
        TextAsset json = Resources.Load<TextAsset>(nombreArchivoResources);

        if (json == null)
        {
            Debug.LogError($"No se encontro el archivo '{nombreArchivoResources}' en Resources. " +
                            "Asegurate de moverlo a Assets/Resources/.");
            return new List<Club>();
        }

        LigaData data = JsonUtility.FromJson<LigaData>(json.text);

        if (data == null || data.equipos == null)
        {
            Debug.LogError("El JSON de la liga no se pudo parsear correctamente.");
            return new List<Club>();
        }

        // Generamos los atributos de cada jugador una sola vez, al cargar
        foreach (Club club in data.equipos)
        {
            foreach (Jugador jugador in club.jugadores)
            {
                jugador.GenerarAtributos();
            }
        }

        Debug.Log($"Liga cargada: {data.equipos.Count} equipos.");
        return data.equipos;
    }

    /// <summary>
    /// Busca un club por nombre exacto dentro de una lista ya cargada.
    /// </summary>
    public static Club BuscarClub(List<Club> equipos, string nombre)
    {
        return equipos.Find(c => c.nombre == nombre);
    }
}
