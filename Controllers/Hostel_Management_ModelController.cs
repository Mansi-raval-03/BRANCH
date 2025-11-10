using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using MR_Practical_Test.Models;

namespace MR_Practical_Test.Controllers
{
    public class Hostel_Management_ModelController : Controller
    {
        private readonly Hostel_DB_Management _context;

        // Constructor injection for the database context
        public Hostel_Management_ModelController()
        {
            _context = new Hostel_DB_Management();
        }

        // GET: Hostel_Management_Model
        public async Task<ActionResult> Index(int? roomNo)
        {
            var query = _context.hostel_Management_Models.AsQueryable();

            if (roomNo.HasValue)
            {
                query = query.Where(a => a.RoomNo == roomNo.Value);
            }

            var model = await query.ToListAsync();
            ViewBag.SelectedRoomNo = roomNo;

            return View(model);
        }

        // GET: Hostel_Management_Model/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var hostel = await _context.hostel_Management_Models.FindAsync(id);
            if (hostel == null) return HttpNotFound();

            return View(hostel);
        }

        // GET: Hostel_Management_Model/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Hostel_Management_Model/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "AllocationId,StudentId,HostelName,RoomNo,BedNo,AllocationDate,IsActive")] Hostel_Management_Model hostel)
        {
            if (ModelState.IsValid)
            {
                _context.hostel_Management_Models.Add(hostel);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(hostel);
        }

        // GET: Hostel_Management_Model/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var hostel = await _context.hostel_Management_Models.FindAsync(id);
            if (hostel == null) return HttpNotFound();

            return View(hostel);
        }

        // POST: Hostel_Management_Model/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "AllocationId,StudentId,HostelName,RoomNo,BedNo,AllocationDate,IsActive")] Hostel_Management_Model hostel)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(hostel).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(hostel);
        }

        // GET: Hostel_Management_Model/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var hostel = await _context.hostel_Management_Models.FindAsync(id);
            if (hostel == null) return HttpNotFound();

            return View(hostel);
        }

        // POST: Hostel_Management_Model/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var hostel = await _context.hostel_Management_Models.FindAsync(id);
            if (hostel != null)
            {
                _context.hostel_Management_Models.Remove(hostel);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // Hostel-wise Room Summary Report
        public async Task<ActionResult> RoomSummary()
        {
            var summary = await _context.hostel_Management_Models
                .GroupBy(a => new { a.HostelName, a.RoomNo })
                .Select(g => new RoomSummary
                {
                    HostelName = g.Key.HostelName,
                    RoomNo = g.Key.RoomNo,
                    TotalStudents = g.Count()
                })
                .OrderBy(r => r.HostelName)
                .ThenBy(r => r.RoomNo)
                .ToListAsync();
            return View(summary);
        }

        // Hostel-wise Room Listing Report
        public ActionResult RoomListing()
        {
            var report = _context.hostel_Management_Models
                .Select(a => new RoomListing
                {
                    HostelName = a.HostelName,
                    RoomNo = a.RoomNo
                })
                .Distinct()
                .OrderBy(r => r.HostelName)
                .ThenBy(r => r.RoomNo)
                .ToList();
            return View(report);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
