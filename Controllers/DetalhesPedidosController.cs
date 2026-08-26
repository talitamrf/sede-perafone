using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SedePerafone.Data;
using SedePerafone.Models;

namespace SedePerafone.Controllers
{
    public class DetalhesPedidosController : Controller
    {
        private readonly SedePerafoneContext _context;

        public DetalhesPedidosController(SedePerafoneContext context)
        {
            _context = context;
        }

        // GET: DetalhesPedidos
        public async Task<IActionResult> Index()
        {
            return View(await _context.DetalhesPedidos.ToListAsync());
        }

        // GET: DetalhesPedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalhesPedidos = await _context.DetalhesPedidos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (detalhesPedidos == null)
            {
                return NotFound();
            }

            return View(detalhesPedidos);
        }

        // GET: DetalhesPedidos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DetalhesPedidos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdProduto,IdPedido,Quantidade,Desconto")] DetalhesPedidos detalhesPedidos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(detalhesPedidos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(detalhesPedidos);
        }

        // GET: DetalhesPedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalhesPedidos = await _context.DetalhesPedidos.FindAsync(id);
            if (detalhesPedidos == null)
            {
                return NotFound();
            }
            return View(detalhesPedidos);
        }

        // POST: DetalhesPedidos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdProduto,IdPedido,Quantidade,Desconto")] DetalhesPedidos detalhesPedidos)
        {
            if (id != detalhesPedidos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalhesPedidos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalhesPedidosExists(detalhesPedidos.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(detalhesPedidos);
        }

        // GET: DetalhesPedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalhesPedidos = await _context.DetalhesPedidos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (detalhesPedidos == null)
            {
                return NotFound();
            }

            return View(detalhesPedidos);
        }

        // POST: DetalhesPedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalhesPedidos = await _context.DetalhesPedidos.FindAsync(id);
            _context.DetalhesPedidos.Remove(detalhesPedidos);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DetalhesPedidosExists(int id)
        {
            return _context.DetalhesPedidos.Any(e => e.Id == id);
        }
    }
}
