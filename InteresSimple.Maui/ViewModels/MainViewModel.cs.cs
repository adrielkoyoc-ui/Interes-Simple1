
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;
using System.Globalization;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _montoInicial = "1000";

        [ObservableProperty]
        private string _tasaInteres = "15";

        [ObservableProperty]
        private string _duracionAnios = "4";

        [ObservableProperty]
        private string _interesDelPeriodo = "";

        [ObservableProperty]
        private string _importeTotalPagado = "";

        [RelayCommand]
        private void Calcular()
        {
            if (decimal.TryParse(MontoInicial, out decimal monto) &&
                decimal.TryParse(TasaInteres, out decimal tasa) &&
                decimal.TryParse(DuracionAnios, out decimal duracion))
            {
                if (monto < 0 || tasa < 0 || duracion < 0)
                    return;

                decimal interes =
                    CalculadoraInteresSimple.CalcularInteresDelPeriodo(
                        monto, tasa, duracion);

                decimal total =
                    CalculadoraInteresSimple.CalcularImporteTotalPagado(
                        monto, tasa, duracion);

                InteresDelPeriodo = interes.ToString(
                    "C2", CultureInfo.GetCultureInfo("en-US"));

                ImporteTotalPagado = total.ToString(
                    "C2", CultureInfo.GetCultureInfo("en-US"));
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            MontoInicial = string.Empty;
            TasaInteres = string.Empty;
            DuracionAnios = string.Empty;
            InteresDelPeriodo = string.Empty;
            ImporteTotalPagado = string.Empty;
        }
    }
}

