using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Wordle.Data;
using Wordle.Models;

namespace Wordle.Controllers
{
    public class WordleModelsController : Controller
    {
        private readonly WordleContext _context;

        public WordleModelsController(WordleContext context)
        {
            _context = context;
        }

        // GET: WordleModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.GameWords.ToListAsync());
        }

        // GET: WordleModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordleModel = await _context.GameWords
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordleModel == null)
            {
                return NotFound();
            }

            return View(wordleModel);
        }

        // GET: WordleModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: WordleModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Letters")] WordleModel wordleModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wordleModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(wordleModel);
        }

        // GET: WordleModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordleModel = await _context.GameWords.FindAsync(id);
            if (wordleModel == null)
            {
                return NotFound();
            }
            return View(wordleModel);
        }

        // POST: WordleModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Letters")] WordleModel wordleModel)
        {
            if (id != wordleModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(wordleModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WordleModelExists(wordleModel.Id))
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
            return View(wordleModel);
        }

        // GET: WordleModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wordleModel = await _context.GameWords
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wordleModel == null)
            {
                return NotFound();
            }

            return View(wordleModel);
        }

        // POST: WordleModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var wordleModel = await _context.GameWords.FindAsync(id);
            if (wordleModel != null)
            {
                _context.GameWords.Remove(wordleModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool WordleModelExists(int id)
        {
            return _context.GameWords.Any(e => e.Id == id);
        }
    }
}
