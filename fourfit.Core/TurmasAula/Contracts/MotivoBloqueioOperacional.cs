namespace fourfit.Core.TurmasAula.Contracts
{
    public enum MotivoBloqueioOperacional
    {
        ClienteNaoEncontrado = 1,
        ClienteForaDoContexto = 2,
        ContratoOperacionalInexistente = 3,
        ContratoOperacionalVencido = 4,
        ContratoOperacionalCongelado = 5,
        ContratoSemAcessoLivre = 6,
        ModalidadeSemCheckin = 7,
        LimiteSemanalExcedido = 8,
        PendenciaFinanceira = 9,
        TurmaInativa = 10,
        ReservaConflitanteNoDia = 11,
        CheckinConflitanteNoDia = 12,
        ReservaDuplicadaTurma = 13,
        TurmaLotadaSemListaEspera = 14,
        OrigemCheckinInvalida = 15,
        CheckinRecenteExistente = 16,
        ReservaNaoPertenceAoCliente = 17,
        ReservaForaDoContexto = 18,
        ReservaNaoPertenceATurma = 19,
        AlunoSemReservaAtiva = 20,
        AlunoEmListaEspera = 21,
        ContratoOperacionalSuspenso = 22,
        ContratoOperacionalCancelado = 23,
        ContratoOperacionalRascunho = 24
    }
}
