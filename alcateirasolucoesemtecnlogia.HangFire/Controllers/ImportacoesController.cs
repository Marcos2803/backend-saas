using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;

namespace alcateirasolucoesemtecnlogia.HangFire.Controllers
{
    public class ImportacoesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ImportacoesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task BuscarMensalidadesVencidas()
        {
            try
            {
                var resultado = await _unitOfWork.BaseRepository<TipoConta>().BuscarTodos();
                if (resultado != null && resultado.Any()) {
                
                 resultado.ToList();
                }
                else
                {
                   NoContent();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
