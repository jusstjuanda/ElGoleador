using UnityEngine;

/// <summary>
/// Controla las finanzas del club: sueldo del cuerpo tecnico,
/// compra/venta de jugadores, ingresos por resultados.
/// </summary>
public class Presupuesto
{
    public int saldo;

    public Presupuesto(int saldoInicial)
    {
        saldo = saldoInicial;
    }

    public bool PuedeGastar(int monto) => saldo >= monto;

    public bool Gastar(int monto)
    {
        if (!PuedeGastar(monto))
        {
            Debug.LogWarning("Presupuesto insuficiente.");
            return false;
        }
        saldo -= monto;
        return true;
    }

    public void Ingresar(int monto)
    {
        saldo += monto;
    }

    /// <summary>
    /// Ingreso automatico por resultado de partido (taquilla, premios).
    /// </summary>
    public void IngresoPorResultado(bool gano, bool empato)
    {
        if (gano) Ingresar(Random.Range(80_000, 150_000));
        else if (empato) Ingresar(Random.Range(40_000, 80_000));
        else Ingresar(Random.Range(20_000, 40_000));
    }
}
