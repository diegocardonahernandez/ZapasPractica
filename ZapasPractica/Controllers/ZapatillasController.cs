using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ZapasPractica.Models;
using ZapasPractica.Repositores;

namespace ZapasPractica.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryPractica repo;

        public ZapatillasController(RepositoryPractica repo)
        {
            this.repo = repo;
        }
        public async Task <IActionResult> Zapatillas()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync();
            return View(zapatillas);
        }

        public async Task<IActionResult> Details(int id)
        {
            Zapatilla zapatilla = await this.repo.GetZapatillaDetailsAsync(id);
            return View(zapatilla);
        }

        public async Task<IActionResult> _ImagenesZapatilla(int id, int? posicion)
        {
            if(posicion == null)
            {
                posicion = 1;
            }

            int numRegistros = await this.repo.GetregistrosImagenesZapatillaAsync(id);

            int siguiente = posicion.Value + 1;
            if (siguiente > numRegistros)
            {
                siguiente = numRegistros;
            }

            int anterior = posicion.Value - 1;
            if (anterior < 1)
            {
                anterior = 1;
            }

            ViewData["ULTIMO"] = numRegistros;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ANTERIOR"] = anterior;

            ImagenZapatilla imagen = await this.repo.GetImagenZapatillaPosicionAsync(id, posicion.Value);

            return PartialView("_ImagenesZapatilla", imagen);

        }

    }
}
