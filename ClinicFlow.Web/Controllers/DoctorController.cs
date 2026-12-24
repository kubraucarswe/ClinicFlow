using ClinicFlow.Business.Interfaces;
using ClinicFlow.Entities.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicFlow.Web.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IDepartmentService _departmentService;

        public DoctorController(
            IDoctorService doctorService,
            IDepartmentService departmentService)
        {
            _doctorService = doctorService;
            _departmentService = departmentService;
        }

        // Doktorları listeleme ve arama
        public async Task<IActionResult> Index(string? searchTerm)
        {
            var doctors = string.IsNullOrWhiteSpace(searchTerm)
                ? await _doctorService.GetAllDoctorsAsync()
                : await _doctorService.SearchDoctorsAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            return View(doctors);
        }

        // Doktor ekleme sayfası
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();
            return View();
        }

        // Doktor ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync();
                return View(doctor);
            }

            try
            {
                await _doctorService.AddDoctorAsync(doctor);
                TempData["Success"] = "Doktor başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentsAsync();
                return View(doctor);
            }
        }

        // Doktor düzenleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);

            if (doctor == null)
                return NotFound();

            await LoadDepartmentsAsync();

            return View(doctor);
        }

        // Doktor düzenleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync();
                return View(doctor);
            }

            try
            {
                await _doctorService.UpdateDoctorAsync(doctor);
                TempData["Success"] = "Doktor bilgileri güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadDepartmentsAsync();
                return View(doctor);
            }
        }

        // Doktoru pasife alma işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _doctorService.DeleteDoctorAsync(id);

            TempData["Success"] = "Doktor pasife alındı.";

            return RedirectToAction(nameof(Index));
        }
        // Pasif doktorları listeleme
        [HttpGet]
        public async Task<IActionResult> InactiveDoctors()
        {
            var doctors = await _doctorService.GetInactiveDoctorsAsync();

            return View(doctors);
        }

        // Doktoru tekrar aktif etme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            await _doctorService.ActivateDoctorAsync(id);

            TempData["Success"] = "Doktor tekrar aktif edildi.";

            return RedirectToAction(nameof(InactiveDoctors));
        }

        // Bölüm listesini dropdown için hazırlama
        private async Task LoadDepartmentsAsync()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            ViewBag.Departments = new SelectList(
                departments,
                "Id",
                "Name");
        }
    }
}