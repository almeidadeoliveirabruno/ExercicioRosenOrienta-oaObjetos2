using Academico.Models;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers
{
    public class DepartamentoController : Controller
    {
        private static List<Departamento> _departamentos = new List<Departamento>();
        public IActionResult Index()
        {
            return View(_departamentos);
        }
        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Departamento departamento)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    departamento.DepartamentoID = _departamentos.Select(d => d.DepartamentoID).DefaultIfEmpty(0).Max() + 1;
                    _departamentos.Add(departamento);
                    return RedirectToAction("Index");
                }
                return View(departamento);
            }
            catch
            {
                return View(departamento);
            }
        }

        public IActionResult Edit(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Departamento departamento)
        {
            if (ModelState.IsValid)
            {
                _departamentos.Remove(_departamentos.Where(d => d.DepartamentoID == departamento.DepartamentoID).First());
                _departamentos.Add(departamento);
                return RedirectToAction("Index");
            }
            return View(departamento);
        }

        public IActionResult Details(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        public IActionResult Delete(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var departamento = _departamentos.FirstOrDefault(d => d.DepartamentoID == id);
            if (departamento == null)
            {
                return NotFound();
            }
            _departamentos.Remove(departamento);
            return RedirectToAction("Index");
        }
    }
}
