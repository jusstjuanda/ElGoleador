using UnityEngine;

/// <summary>
/// Representa a un jugador dentro de un plantel.
/// Los datos base (nombre, posicion, nacionalidad) vienen del JSON de la liga.
/// Los atributos de juego (ritmo, tiro, etc.) se generan una sola vez
/// la primera vez que el jugador se usa en una simulacion.
/// </summary>
[System.Serializable]
public class Jugador
{
    // -----------------------------------------------------
    // DATOS BASE (vienen del JSON)
    // -----------------------------------------------------
    public string nombre;
    public string posicion;     // "POR", "DEF", "MED", "DEL"
    public string nacionalidad;
    public int dorsal;
    public bool suplente;

    // -----------------------------------------------------
    // ATRIBUTOS DE JUEGO (se generan en runtime)
    // -----------------------------------------------------
    public int ritmo;
    public int tiro;
    public int pase;
    public int defensa;
    public int fisico;

    public int edad = 24;
    public int moral = 70;       // 0-100, afecta rendimiento
    public bool lesionado = false;

    public int Overall
    {
        get
        {
            return Mathf.RoundToInt(
                (ritmo + tiro + pase + defensa + fisico) / 5f
            );
        }
    }

    /// <summary>
    /// Genera atributos base segun la posicion del jugador.
    /// Se llama una sola vez al cargar el club por primera vez.
    /// </summary>
    public void GenerarAtributos()
    {
        switch (posicion)
        {
            case "POR":
                defensa = Random.Range(55, 85);
                fisico = Random.Range(55, 80);
                ritmo = Random.Range(40, 65);
                pase = Random.Range(35, 60);
                tiro = Random.Range(20, 40);
                break;

            case "DEF":
                defensa = Random.Range(55, 85);
                fisico = Random.Range(55, 82);
                ritmo = Random.Range(45, 75);
                pase = Random.Range(45, 70);
                tiro = Random.Range(25, 50);
                break;

            case "MED":
                pase = Random.Range(55, 85);
                ritmo = Random.Range(50, 78);
                fisico = Random.Range(50, 75);
                defensa = Random.Range(40, 70);
                tiro = Random.Range(40, 70);
                break;

            case "DEL":
                tiro = Random.Range(55, 88);
                ritmo = Random.Range(55, 82);
                fisico = Random.Range(45, 75);
                pase = Random.Range(40, 68);
                defensa = Random.Range(15, 40);
                break;

            default:
                ritmo = tiro = pase = defensa = fisico = Random.Range(45, 65);
                break;
        }

        // Suplentes arrancan un poco por debajo del titular promedio
        if (suplente)
        {
            ritmo = Mathf.RoundToInt(ritmo * 0.9f);
            tiro = Mathf.RoundToInt(tiro * 0.9f);
            pase = Mathf.RoundToInt(pase * 0.9f);
            defensa = Mathf.RoundToInt(defensa * 0.9f);
            fisico = Mathf.RoundToInt(fisico * 0.9f);
        }
    }
}
