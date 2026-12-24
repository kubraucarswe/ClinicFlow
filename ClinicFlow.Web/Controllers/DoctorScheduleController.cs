using ClinicFlow.Business.Interfaces;
using ClinicFlow.Entities.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicFlow.Web.Controllers
{
    public class DoctorScheduleController : Controller
    {
        private readonly IDoctorScheduleService _scheduleService;
        private readonly IDoctorService _doctorService;

        public DoctorScheduleController(
            IDoctorScheduleService scheduleService,
            IDoctorService doctorService)
        {
            _scheduleService = scheduleService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _scheduleService.GetAllAsync();
            return View(schedules);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDoctorsAsync();

            var schedule = new DoctorSchedule
            {
                IsAvailable = true
            };

            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DoctorSchedule schedule)
        {
            ModelState.Remove(nameof(DoctorSchedule.Doctor));

            if (!ModelState.IsValid)
            {
                await LoadDoctorsAsync();
                return View(schedule);
            }

            var result = await _scheduleService.CreateAsync(schedule);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "Bu doktor için seçilen günde zaten bir çalışma programı var veya saat aralığı geçersiz.");

                await LoadDoctorsAsync();
                return View(schedule);
            }

            TempData["Success"] = "Çalışma programı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var schedule = await _scheduleService.GetByIdAsync(id);

            if (schedule == null)
                return NotFound();

            await LoadDoctorsAsync();

            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DoctorSchedule schedule)
        {
            ModelState.Remove(nameof(DoctorSchedule.Doctor));

            if (!ModelState.IsValid)
            {
                await LoadDoctorsAsync();
                return View(schedule);
            }

            var result = await _scheduleService.UpdateAsync(schedule);

            if (!result)
            {
                ModelState.AddModelError(
                    "",
                    "Bu doktor için seçilen günde zaten bir çalışma programı var veya saat aralığı geçersiz.");

                await LoadDoctorsAsync();
                return View(schedule);
            }

            TempData["Success"] = "Çalışma programı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _scheduleService.DeleteAsync(id);

            TempData["Success"] = "Çalışma programı silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDoctorsAsync()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();

            ViewBag.Doctors = new SelectList(
                doctors.Where(d => d.IsActive).Select(d => new
                {
                    d.Id,
                    FullName = d.FirstName + " " + d.LastName
                }),
                "Id",
                "FullName");
        }
    }
}
