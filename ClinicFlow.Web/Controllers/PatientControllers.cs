using ClinicFlow.Business.Interfaces;
using ClinicFlow.Entities.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClinicFlow.Web.Controllers
{
    public class PatientController : Controller
    {
        private readonly IPatientService _patientService;

        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

       // Hasta listesi ve arama
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var patients = await _patientService.SearchPatientsAsync(searchTerm ?? "");

            ViewBag.SearchTerm = searchTerm;

            return View(patients);
        }

        // Hasta ekleme sayfası
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Hasta ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            try
            {
                await _patientService.AddPatientAsync(patient);

                TempData["Success"] = "Hasta başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(patient);
            }
        }

        // Hasta güncelleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);

            if (patient == null)
            {
               return NotFound();
           }

        return View(patient);
        }

        // Hasta güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Patient patient)
        {
            try
            {
                await _patientService.UpdatePatientAsync(patient);

                TempData["Success"] = "Hasta bilgileri başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(patient);
            }
        }

        // Hasta silme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _patientService.DeletePatientAsync(id);

                TempData["Success"] = "Hasta başarıyla silindi.";
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}