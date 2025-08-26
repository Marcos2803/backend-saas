using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels
{
    public class ClientesSistemaViewModel
    {
        [Required(ErrorMessage ="Nome Fantasia é obrigatório")]
        public string? NomeFantasia { get; set; }
        [Required(ErrorMessage = "Nome Proprietário é obrigatório")]
        public string? NomeProprietario { get; set; }
        [Required(ErrorMessage = "E-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail invalido")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Site é obrigatório")]
        public string? Site { get; set; }
        [Required(ErrorMessage = "CNPJ ou CPF é obrigatório")]
        public string? Cnpj { get; set; }
        public string? CnpjMask { get; set; }
        [Required(ErrorMessage = "Contato é obrigatório")]
        public string? Contato { get; set; }
        [Required(ErrorMessage = "Endereço é obrigatório")]
        public string? Endereco { get; set; }
        [Required(ErrorMessage = "Número é obrigatório")]
        public int Numero { get; set; }
        [Required(ErrorMessage = "Bairro é obrigatório")]
        public string? Bairro { get; set; }
        [Required(ErrorMessage = "Cidade é obrigatório")]
        public string? Cidade { get; set; }
        [Required(ErrorMessage = "Estado é obrigatório")]
        public string? Estado { get; set; }
        [Required(ErrorMessage = "CEP é obrigatório")]
        public string? CEP { get; set; }
        public bool Ativo{get; set; }
        [Required(ErrorMessage = "Quantidade de funcionários é obrigatório")]
        public long? QuantidadeFuncionarios { get; set; }
    }
}
