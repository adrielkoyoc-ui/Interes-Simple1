using System;
using System.Collections.Generic;
using System.Text;


namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(
            decimal montoInicial,
            decimal tasaInteres,
            decimal duracionAnios)
        {
            return montoInicial * (tasaInteres / 100) * duracionAnios;
        }

        public static decimal CalcularImporteTotalPagado(
            decimal montoInicial,
            decimal tasaInteres,
            decimal duracionAnios)
        {
            decimal interes = CalcularInteresDelPeriodo(
                montoInicial,
                tasaInteres,
                duracionAnios);

            return montoInicial + interes;
        }
    }
}
