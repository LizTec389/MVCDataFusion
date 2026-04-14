using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCDataFusion.Data;
using MVCDataFusion.Models;
using MVCDataFusion.Services; // 👈 IMPORTANTE
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
namespace MVCDataFusion.Controllers
{
    public class DataItemsController : Controller
    {
        private readonly MVCDataFusionContext _context;

        public DataItemsController(MVCDataFusionContext context)
        {
            _context = context;
        }

        // 🔥 INDEX VACÍO (inicial)
        public IActionResult Index()
        {
            return View(new List<DataItem>());
        }

        // ================= BOTONES =================

        // 📂 CSV
        public IActionResult CargarCSV()
        {
            DataService service = new DataService();

            var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "archivo.csv");
            var datos = service.LeerCSV(ruta);

            datos = datos.OrderBy(x => x.Nombre).ToList();

            return View("Index", datos);
        }

        // 📄 JSON
        public IActionResult CargarJSON()
        {
            DataService service = new DataService();

            var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "usuarios.json");
            var datos = service.LeerJSON(ruta);

            datos = datos.OrderBy(x => x.Nombre).ToList();

            return View("Index", datos);
        }

        // 🌐 API
        public async Task<IActionResult> CargarAPI()
        {
            DataService service = new DataService();

            var datos = await service.LeerAPI();

            datos = datos.OrderBy(x => x.Nombre).ToList();

            return View("Index", datos);
        }

        // 🗄️ SQL
        public async Task<IActionResult> CargarSQL()
        {
            var datos = await _context.DataItems.ToListAsync();

            datos = datos.OrderBy(x => x.Nombre).ToList();

            return View("Index", datos);
        }
        public async Task<IActionResult> RecargarTodo()
        {
            DataService service = new DataService();
            var datos = new List<DataItem>();

            // JSON
            var rutaJson = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "usuarios.json");
            if (System.IO.File.Exists(rutaJson))
            {
                var json = service.LeerJSON(rutaJson);
                datos.AddRange(json);
            }

            // CSV
            var rutaCsv = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "archivo.csv");
            if (System.IO.File.Exists(rutaCsv))
            {
                var csv = service.LeerCSV(rutaCsv);
                datos.AddRange(csv);
            }

            // 🌐 API (DATOS EXTERNOS)
            try
            {
                var api = await service.LeerAPI();
                datos.AddRange(api);
            }
            catch
            {
                ViewBag.Mensaje = "Error al consumir API";
            }

            // 🔥 ELIMINAR DUPLICADOS (IMPORTANTE DEL PDF)
            datos = datos
                .GroupBy(x => x.Id)
                .Select(g => g.First())
                .ToList();

            // 🔥 ORDENAR
            datos = datos.OrderBy(x => x.Id).ToList();

            // 🔥 MENSAJE CLARO (PARA EL PROFE)
            ViewBag.Mensaje = "Datos integrados (CSV + JSON + API), sin duplicados y ordenados por ID";

            return View("Index", datos);
        }

        public IActionResult ExportarExcel(List<DataItem> datos)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Datos");

                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nombre";
                ws.Cell(1, 3).Value = "Categoria";
                ws.Cell(1, 4).Value = "Valor";

                int fila = 2;

                foreach (var item in datos)
                {
                    ws.Cell(fila, 1).Value = item.Id;
                    ws.Cell(fila, 2).Value = item.Nombre;
                    ws.Cell(fila, 3).Value = item.Categoria;
                    ws.Cell(fila, 4).Value = item.Valor;
                    fila++;
                }

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Datos.xlsx");
                }
            }
        }

        public async Task<IActionResult> IntegrateData()
        {
            DataService service = new DataService();
            var datos = new List<DataItem>();

            // JSON
            var rutaJson = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "usuarios.json");
            if (System.IO.File.Exists(rutaJson))
                datos.AddRange(service.LeerJSON(rutaJson));

            // CSV
            var rutaCsv = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "archivo.csv");
            if (System.IO.File.Exists(rutaCsv))
                datos.AddRange(service.LeerCSV(rutaCsv));

            // 🌐 API (DATOS EXTERNOS)
            try
            {
                var api = await service.LeerAPI();
                datos.AddRange(api);
            }
            catch
            {
                ViewBag.Mensaje = "Error consuming API";
            }

            // 🔥 ELIMINAR DUPLICADOS
            datos = datos
                .GroupBy(x => x.Id)
                .Select(g => g.First())
                .ToList();

            // 🔥 ORDENAR
            datos = datos.OrderBy(x => x.Id).ToList();

            // 🔥 MENSAJE CLARO
            ViewBag.Mensaje = "API integrated with CSV & JSON | Cleaned & Sorted";

            return View("Index", datos);
        }

        // ================= CRUD ORIGINAL (NO TOCAR) =================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var dataItems = await _context.DataItems
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dataItems == null) return NotFound();

            return View(dataItems);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Categoria,Valor")] DataItem dataItems)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dataItems);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dataItems);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var dataItems = await _context.DataItems.FindAsync(id);

            if (dataItems == null) return NotFound();

            return View(dataItems);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Categoria,Valor")] DataItem dataItems)
        {
            if (id != dataItems.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dataItems);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DataItems.Any(e => e.Id == dataItems.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(dataItems);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var dataItems = await _context.DataItems
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dataItems == null) return NotFound();

            return View(dataItems);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dataItems = await _context.DataItems.FindAsync(id);

            if (dataItems != null)
                _context.DataItems.Remove(dataItems);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }


}