namespace alcateirasolucoesemtecnlogia.HangFire.Servicos
{
    public class TarefasServices
    {
        public async Task PrimeiraTarefaAsync()
        {
            await Task.Run(() =>
            {
                Console.WriteLine("Primeira tarefa executada");
            });
        }
    }
}
