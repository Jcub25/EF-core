using EF_core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MiPrimeraAppMVC.Controllers
{
    public class PersonasController : Controller
    {
        private readonly MiPrimeraDbContext _context;

        public PersonasController(MiPrimeraDbContext context)
        {
            _context = context;
        }

        // Para hacer el listado general por nombre y mostrar el promedio de edad
        public IActionResult Index()
        {
            // Ordenar por nombre
            var personas = _context.Personas
                                   .OrderBy(p => p.Nombre)
                                   .ToList();

            // Ordenar por edad
            ViewBag.PromedioEdad = personas.Any()
                ? personas.Average(p => p.Edad)
                : 0;

            return View(personas);
        }

        //Para crear persona
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Persona model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Personas.Add(model);
            _context.SaveChanges();

            TempData["Mensaje"] = $"Persona '{model.Nombre}' registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Para filtrar por mayores de edad
        public IActionResult MayoresDeEdad()
        {
            var mayores = _context.Personas.Where(p => p.Edad >= 18).ToList();
            return View("Index", mayores);
        }

        // Para buscar personas
        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Buscar(string nombre, int? edad)
        {
            var query = _context.Personas.AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
            {
                query = query.Where(p => p.Nombre.Contains(nombre));
            }

            if (edad.HasValue)
            {
                query = query.Where(p => p.Edad == edad.Value);
            }

            var resultado = query.ToList();

            return View("Buscar", resultado);
        }

        // Para editar una persona
        public IActionResult Edit(int id)
        {
            var persona = _context.Personas.Find(id);

            if (persona == null)
                return NotFound();

            return View(persona);
        }

        [HttpPost]
        public IActionResult Edit(int id, Persona model)
        {
            var personaOriginal = _context.Personas.Find(id);

            if (personaOriginal == null)
                return NotFound();

            // Para actualizar los campos que ingresamos
            personaOriginal.Nombre = model.Nombre;
            personaOriginal.Edad = model.Edad;
            personaOriginal.Email = model.Email;

            _context.SaveChanges(); //Siempre para guardar los cambios

            TempData["Mensaje"] = "Registro actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }



        // Para eliminar una persona
        public IActionResult Delete(int id)
        {
            var persona = _context.Personas.Find(id);

            if (persona == null)
                return NotFound();

            return View(persona);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var persona = _context.Personas.Find(id);

            if (persona != null)
            {
                _context.Personas.Remove(persona);
                _context.SaveChanges();

                TempData["Mensaje"] = $"Persona '{persona.Nombre}' eliminada.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Para buscar una persona en especifico
        public IActionResult BuscarPorNombre(string nombre)
        {
            var persona = _context.Personas
                .Where(p => p.Nombre == nombre)
                .FirstOrDefault();

            if (persona == null)
            {
                TempData["Mensaje"] = "No se encontró la persona.";
                return RedirectToAction(nameof(Index));
            }

            return View("Details", persona);
        }

        // Para ver los detalles cuando el usuario haga clic en ver
        public IActionResult Details(int id)
        {
            var persona = _context.Personas.Find(id);

            if (persona == null)
                return NotFound();

            return View(persona);
        }
    }
}
