using Microsoft.AspNetCore.Mvc;
using StudentWorkshopPortal.Models;
using StudentWorshopPortal.Models;
using StudentWorshopPortal.Services;

namespace StudentWorkshopPortal.Controllers
{
    public class WorkshopController : Controller
    {
        private readonly WorkshopService _workshopService;
        private readonly RegistrationService _registrationService;

        public WorkshopController(
            WorkshopService workshopService,
            RegistrationService registrationService)
        {
            _workshopService = workshopService;
            _registrationService = registrationService;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Workshops";

            List<Workshop> workshops = _workshopService.GetWorkshops();

            return View(workshops);
        }

        public IActionResult Details(int id)
        {
            List<Workshop> workshops = _workshopService.GetWorkshops();

            Workshop? workshop = workshops.FirstOrDefault(w => w.Id == id);

            if (workshop == null)
            {
                return NotFound();
            }

            ViewData["Title"] = workshop.Title;

            return View(workshop);

        }

        // GET: /Workshop/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Workshop/Create
        [HttpPost]
        public IActionResult Create(Workshop workshop)
        {
            if (!ModelState.IsValid)
            {
                return View(workshop);
            }

            _workshopService.AddWorkshop(workshop);

            return RedirectToAction("Index");
        }

        // GET: /Workshop/Edit/1
        public IActionResult Edit(int id)
        {
            var workshops = _workshopService.GetWorkshops();

            var workshop = workshops.FirstOrDefault(w => w.Id == id);

            if (workshop == null)
            {
                return NotFound();
            }

            return View(workshop);
        }

        // POST: /Workshop/Edit/1
        [HttpPost]
        public IActionResult Edit(Workshop workshop)
        {
            if (!ModelState.IsValid)
            {
                return View(workshop);
            }

            _workshopService.UpdateWorkshop(workshop);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var workshops = _workshopService.GetWorkshops();
            var workshop = workshops.FirstOrDefault(w => w.Id == id);

            if (workshop == null)
            {
                return NotFound();
            }

            var registrations = _registrationService.GetRegistrations();

            bool hasActiveRegistration = registrations.Any(r =>
                r.WorkshopTitle == workshop.Title
            );

            if (hasActiveRegistration)
            {
                TempData["ErrorMessage"] =
                    "This workshop cannot be deleted because it has active registrations.";

                return RedirectToAction("Index");
            }

            _workshopService.DeleteWorkshop(id);

            TempData["SuccessMessage"] =
                "Workshop deleted successfully.";

            return RedirectToAction("Index");
        }

        public IActionResult Register()
        {
            ViewData["Title"] = "Register for Workshop";
            ViewBag.Workshops = _workshopService.GetWorkshops();

            return View();
        }

        [HttpPost]
        public IActionResult Register(Registration registration)
        {
            ViewData["Title"] = "Register for Workshop";
            ViewBag.Workshops = _workshopService.GetWorkshops();

            if (!ModelState.IsValid)
            {
                return View(registration);
            }

            _registrationService.SaveRegistration(registration);

            TempData["SuccessMessage"] =
                $"Thank you, {registration.StudentFullName}. Your registration has been submitted successfully.";

            return RedirectToAction("Registrations");
        }

        public IActionResult Registrations()
        {
            ViewData["Title"] = "My Registrations";

            List<Registration> registrations =
                _registrationService.GetRegistrations();

            return View(registrations);
        }

        [HttpPost]
        public IActionResult Withdraw(int id)
        {
            _registrationService.WithdrawRegistration(id);

            TempData["SuccessMessage"] =
                "The registration has been withdrawn successfully.";

            return RedirectToAction("Registrations");
        }
    }
}