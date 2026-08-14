using UnityEngine;

/// <summary>
/// Resultado de un partido simulado.
/// </summary>
public struct ResultadoPartido
{
    public int golesLocal;
    public int golesVisitante;
    public string golesDetalle; // texto simple: quien anoto, en que minuto

    public bool GanoLocal => golesLocal > golesVisitante;
    public bool GanoVisitante => golesVisitante > golesLocal;
    public bool Empate => golesLocal == golesVisitante;
}

/// <summary>
/// Simula el resultado de un partido entre dos clubes,
/// usando el Overall de titulares de cada equipo como base de probabilidad.
/// Reemplaza la logica de gol/asistencia individual del codigo viejo:
/// ahora el resultado es del EQUIPO, no de un jugador que vos controlás.
/// </summary>
public static class SimuladorPartido
{
    public static ResultadoPartido Simular(Club local, Club visitante, int bonusTacticoLocal = 0)
    {
        int overallLocal = local.OverallTitulares + bonusTacticoLocal + 3; // leve ventaja de local
        int overallVisitante = visitante.OverallTitulares;

        int golesLocal = GenerarGoles(overallLocal, overallVisitante);
        int golesVisitante = GenerarGoles(overallVisitante, overallLocal);

        ResultadoPartido resultado = new ResultadoPartido
        {
            golesLocal = golesLocal,
            golesVisitante = golesVisitante,
            golesDetalle = ArmarDetalle(local, visitante, golesLocal, golesVisitante)
        };

        return resultado;
    }

    private static int GenerarGoles(int overallPropio, int overallRival)
    {
        // Diferencia de nivel entre equipos, acotada para no volverse absurda
        float diferencia = Mathf.Clamp(overallPropio - overallRival, -30, 30);

        // Probabilidad base de cada gol individual (simulamos hasta 6 "intentos" de gol)
        float probabilidadPorIntento = 0.18f + (diferencia / 200f);
        probabilidadPorIntento = Mathf.Clamp(probabilidadPorIntento, 0.05f, 0.45f);

        int goles = 0;
        for (int intento = 0; intento < 6; intento++)
        {
            if (Random.value < probabilidadPorIntento)
                goles++;
        }

        return goles;
    }

    private static string ArmarDetalle(Club local, Club visitante, int golesLocal, int golesVisitante)
    {
        return $"{local.nombre} {golesLocal} - {golesVisitante} {visitante.nombre}";
    }
}
