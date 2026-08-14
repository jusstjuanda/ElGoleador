/// <summary>
/// Representa al DT que maneja el usuario: su carrera, prestigio,
/// contrato actual e historial. Es el "protagonista" del modo carrera.
/// </summary>
[System.Serializable]
public class DirectorTecnico
{
    public string nombre = "DT";
    public string clubActual;

    public int prestigio = 50;        // 0-100, sube/baja con resultados
    public int aniosExperiencia = 0;
    public int contratoAniosRestantes = 1;

    // Historial de logros
    public int titulosLiga = 0;
    public int titulosCopa = 0;
    public int titulosLibertadores = 0;

    // Objetivo que puso la directiva esta temporada
    public string objetivoTemporada = "Evitar el descenso";

    public void SumarPrestigio(int cantidad)
    {
        prestigio = UnityEngine.Mathf.Clamp(prestigio + cantidad, 0, 100);
    }

    public void RegistrarTitulo(string tipo)
    {
        switch (tipo)
        {
            case "Liga":
                titulosLiga++;
                SumarPrestigio(15);
                break;
            case "Copa":
                titulosCopa++;
                SumarPrestigio(10);
                break;
            case "Libertadores":
                titulosLibertadores++;
                SumarPrestigio(25);
                break;
        }
    }
}
