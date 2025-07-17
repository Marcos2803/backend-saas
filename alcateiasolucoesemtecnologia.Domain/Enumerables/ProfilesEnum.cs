using System.Runtime.Serialization;

namespace alcateiasolucoesemtecnologia.Domain.Enumerables
{
    public enum ProfilesEnum
    {
        [EnumMember(Value = "FUNCIONARIO")]
        FUNCIONARIO,
        [EnumMember(Value = "POWERUSER")]
        POWERUSER,
        [EnumMember(Value = "MANAGER")]
        MANAGER,
        [EnumMember(Value = "ADMIN")]
        ADMIN,
        [EnumMember(Value = "GUEST")]
        GUEST,
        [EnumMember(Value = "USUARIO")]
        USUARIO
    }
}
