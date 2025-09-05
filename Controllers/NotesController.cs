using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteJwtMvc.Data;
using NoteJwtMvc.Models;
using System.Security.Claims;

namespace NoteJwtMvc.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly AppDbContext _db;
        public NotesController(AppDbContext db) => _db = db;

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index()
        {
            var notes = await _db.Notes
                .Where(n => n.UserId == CurrentUserId)
                .OrderByDescending(n => n.UpdatedAt ?? n.CreatedAt)
                .ToListAsync();
            return View(notes);
        }

        public IActionResult Create() => View(new Note());

        [HttpPost]
        public async Task<IActionResult> Create(Note note)
        {
            if (!ModelState.IsValid) return View(note);
            note.UserId = CurrentUserId;
            note.CreatedAt = DateTime.UtcNow;
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == CurrentUserId);
            if (note == null) return NotFound();
            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Note model)
        {
            var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == CurrentUserId);
            if (note == null) return NotFound();
            if (!ModelState.IsValid) return View(model);

            note.Title = model.Title;
            note.Content = model.Content;
            note.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var note = await _db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == CurrentUserId);
            if (note == null) return NotFound();
            _db.Notes.Remove(note);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
