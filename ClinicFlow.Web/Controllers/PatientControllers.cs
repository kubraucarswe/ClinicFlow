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

        // Hasta listesi
        public async Task<IActionResult> Index()
        {
            var patients = await _patientService.GetAllPatientsAsync();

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
    }
}