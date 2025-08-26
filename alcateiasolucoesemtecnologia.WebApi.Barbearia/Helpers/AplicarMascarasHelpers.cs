
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Text.RegularExpressions;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Helpers
{
    public class AplicarMascarasHelpers
    {
        public static string AplicaraMascaraCpf(string Cpf)
        {
            if (string.IsNullOrWhiteSpace(Cpf))
                return string.Empty;

            // Remove tudo que não for número
            Cpf = new string(Cpf.Where(char.IsDigit).ToArray());

            // Verifica se tem 11 dígitos
            if (Cpf.Length != 11)
                return Cpf; // Retorna sem máscara se não for válido

            return Convert.ToUInt64(Cpf).ToString(@"000\.000\.000\-00");
        }

        public static string AplicaraMascaraCnpj(string Cpf)
        {
            if (string.IsNullOrWhiteSpace(Cpf))
                return string.Empty;

            // Remove tudo que não for número
            Cpf = new string(Cpf.Where(char.IsDigit).ToArray());

            // Verifica se tem 14 dígitos
            if (Cpf.Length != 14)
                return Cpf; // Retorna sem máscara se não for válido

            return Convert.ToUInt64(Cpf).ToString(@"00\.000\.000\.0000\-00");
        }

        public static string AplicaraMascaraCp(string Cpf)
        {
            if (string.IsNullOrWhiteSpace(Cpf))
                return string.Empty;

            // Remove tudo que não for número
            Cpf = new string(Cpf.Where(char.IsDigit).ToArray());

            // Verifica se tem 8 dígitos
            if (Cpf.Length != 8)
                return Cpf; // Retorna sem máscara se não for válido

            return Convert.ToUInt64(Cpf).ToString(@"00000\-000");
        }

        public static bool ValidarSeTemMascaraCpf(string cpf)
        {
            return Regex.IsMatch(cpf, @"^\d{3}\.\d{3}\.\d{3}-\d{2}$");
        }
    }
}
