using ClinicFlow.Business.Interfaces;
using ClinicFlow.Entities.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicFlow.Web.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public AppointmentController(
            IAppointmentService appointmentService,
            IPatientService patientService,
            IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetAllAsync();
            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            var appointment = new Appointment
            {
                AppointmentDate = DateTime.Now.AddDays(1),
                Status = AppointmentStatus.OnayBekliyor
            };

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
           
            if (appointment.AppointmentDate <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "Geçmiş bir tarihe randevu oluşturulamaz.");
            }
            ModelState.Remove(nameof(Appointment.Patient));
            ModelState.Remove(nameof(Appointment.Doctor));  

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(appointment);
            }

            var result = await _appointmentService.CreateAsync(appointment);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Randevu oluşturulamadı. Doktorun çalışma saatlerini veya mevcut randevularını kontrol edin.");

                await LoadDropdownsAsync();
                return View(appointment);
            }

            TempData["Success"] = "Randevu başarıyla oluşturuldu.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            await LoadDropdownsAsync();

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Appointment appointment)
        {
            if (appointment.AppointmentDate <= DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "Geçmiş bir tarihe randevu oluşturulamaz.");
            }
            ModelState.Remove(nameof(Appointment.Patient));
            ModelState.Remove(nameof(Appointment.Doctor));  

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(appointment);
            }

            var result = await _appointmentService.UpdateAsync(appointment);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Randevu güncellenemedi. Doktorun çalışma saatlerini veya mevcut randevularını kontrol edin.");

                await LoadDropdownsAsync();
                return View(appointment);
            }

            TempData["Success"] = "Randevu başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _appointmentService.CancelAsync(id);

            if (result)
                TempData["Success"] = "Randevu iptal edildi.";
            else
                TempData["Error"] = "Randevu bulunamadı.";

            return RedirectToAction(nameof(Index));
        }

       private async Task LoadDropdownsAsync()
        {
            var patients = await _patientService.GetAllPatientsAsync();
            var doctors = await _doctorService.GetAllDoctorsAsync();

            ViewBag.Patients = new SelectList(
                patients.Select(p => new
                {
                    p.Id,
                    FullName = p.FirstName + " " + p.LastName
                }),
                "Id",
                "FullName");

            ViewBag.Doctors = new SelectList(
                doctors.Select(d => new
                {
                    d.Id,
                    FullName = d.FirstName + " " + d.LastName
                }),
                "Id",
                "FullName");
        }
    }
}
