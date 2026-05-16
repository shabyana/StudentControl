using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudentControl.Data;
using StudentControl.Models;

namespace StudentControl.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentContext _context;

        public StudentsController(StudentContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            return View(await _context.Students.ToListAsync());
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Score")] Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Score")] Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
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
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }

        public IActionResult TotalScore()
        {
            var total = _context.Students.Sum(s => s.Score);
            ViewBag.TotalScore = total;
            return View();
        }

        public IActionResult Best()
        {
            var top = _context.Students.OrderByDescending(s => s.Score).Take(5).ToList();
            return View(top);
        }

        public IActionResult Worst()
        {
            var bottom = _context.Students.OrderBy(s => s.Score).Take(5).ToList();
            return View(bottom);
        }
        [HttpGet]
        public IActionResult GetSumScores()
        {
            var students = _context.Students.ToList();
            int total = students.Sum(s => s.Score);
            return Content($"Cумма баллов: {total}");
        }
        [HttpGet]
        public IActionResult GetSumBestScores()
        {
            var top = _context.Students.OrderByDescending(s => s.Score).Take(5).ToList();
            int total = top.Sum(s => s.Score);
            return Content($"Cумма баллов: {total}");
        }

        [HttpGet]
        public IActionResult GetSumWorstScores()
        {
            var bottom = _context.Students.OrderBy(s => s.Score).Take(5).ToList();
            int total = bottom.Sum(s => s.Score);
            return Content($"Cумма баллов: {total}");
        }
        [HttpGet]
        public IActionResult DownloadJson()
        {
            var students = _context.Students.ToList();
            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true 
            };
            string jsonString = JsonSerializer.Serialize(students, options);
            byte[] fileBytes = System.Text.Encoding.UTF8.GetBytes(jsonString);
            string fileName = $"students_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            return File(fileBytes, "application/json", fileName);
        }
    }
    }
