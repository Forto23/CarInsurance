using System;
using System.Linq;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureeController : Controller
    {
        private InsuranceEntities db = new InsuranceEntities();

        // GET: Insuree
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        // GET: Insuree/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insuree/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                decimal quote = 50; // base $50/month

                // Calculate age
                int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
                if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

                // Age adjustments
                if (age <= 18)
                    quote += 100;
                else if (age <= 25)
                    quote += 50;
                else
                    quote += 25;

                // Car year adjustments
                if (insuree.CarYear < 2000)
                    quote += 25;
                else if (insuree.CarYear > 2015)
                    quote += 25;

                // Car make/model adjustments
                if (!string.IsNullOrEmpty(insuree.CarMake) && insuree.CarMake.ToLower() == "porsche")
                {
                    quote += 25;
                    if (!string.IsNullOrEmpty(insuree.CarModel) && insuree.CarModel.ToLower() == "911 carrera")
                        quote += 25;
                }

                // Speeding tickets
                quote += insuree.SpeedingTickets * 10;

                // DUI
                if (insuree.DUI)
                    quote *= 1.25m;

                // Full coverage
                if (!string.IsNullOrEmpty(insuree.CoverageType) && insuree.CoverageType.ToLower() == "full")
                    quote *= 1.5m;

                // Assign quote
                insuree.Quote = quote;

                db.Insurees.Add(insuree);
                db.SaveChanges();

                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // GET: Insuree/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
                return HttpNotFound();

            return View(insuree);
        }

        // GET: Insuree/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
                return HttpNotFound();

            return View(insuree);
        }

        // POST: Insuree/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Recalculate quote
                decimal quote = 50m;
                int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
                if (insuree.DateOfBirth > DateTime.Now.AddYears(-age)) age--;

                if (age <= 18) quote += 100m;
                else if (age <= 25) quote += 50m;
                else quote += 25m;

                if (insuree.CarYear < 2000) quote += 25m;
                else if (insuree.CarYear > 2015) quote += 25m;

                if (!string.IsNullOrEmpty(insuree.CarMake) && insuree.CarMake.ToLower() == "porsche")
                {
                    quote += 25m;
                    if (!string.IsNullOrEmpty(insuree.CarModel) && insuree.CarModel.ToLower() == "911 carrera")
                        quote += 25m;
                }

                quote += insuree.SpeedingTickets * 10m;

                if (insuree.DUI) quote *= 1.25m;
                if (!string.IsNullOrEmpty(insuree.CoverageType) && insuree.CoverageType.ToLower() == "full")
                    quote *= 1.5m;

                insuree.Quote = quote;

                db.Entry(insuree).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // GET: Insuree/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            Insuree insuree = db.Insurees.Find(id);
            if (insuree == null)
                return HttpNotFound();

            return View(insuree);
        }

        // POST: Insuree/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Insuree insuree = db.Insurees.Find(id);
            if (insuree != null)
            {
                db.Insurees.Remove(insuree);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Admin action (optional)
        public ActionResult Admin()
        {
            var allInsurees = db.Insurees.ToList();
            return View(allInsurees);
        }

    } // <- closing brace for class
} // <- closing brace for namespace
