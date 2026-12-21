using Data_Hospital.Entities;
using HospitalWeb.ViewModels.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Authorization;
using Hospital_Manager.Core.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace HospitalWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> signInManager;
        private readonly UserManager<User> userManager;
        private readonly IHospitalService hospitalService;
        private readonly IDoctorService doctorService;
        private readonly IPatientService patientService;

        public AccountController(
            SignInManager<User> signInManager,
            UserManager<User> userManager,IHospitalService hospitalService
            , IDoctorService doctorService, IPatientService patientService)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
            this.hospitalService = hospitalService;
            this.doctorService = doctorService;
            this.patientService = patientService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpGet]
        //1
        private async Task PopulateRegisterDropdowns()
        {
           ViewBag.Hospitals =new SelectList(await hospitalService.GetAllHospitalsAsync(), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            //1
            var user = await userManager.FindByNameAsync(model.UserName);

            if(user!=null&&await userManager.IsInRoleAsync(user, "Doctor"))
            {
                var doctor = await doctorService.GetDoctorByUserIdAsync(user.Id);

                if (doctor == null || !doctor.IsAccepted)
                {
                    ModelState.AddModelError("", "Vashiqt akaunt vse oshte ne e odobren");
                    return View(model);
                }
            }

            var result = await signInManager.PasswordSignInAsync(
                model.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Hospital");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Грешно потребителско име или парола.");
                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            //2
            await PopulateRegisterDropdowns();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role != "Doctor" && model.Role != "Patient")//1
            {
                ModelState.AddModelError("Role", "Izberete validna rolq");
            }
            if (model.Role == "Doctor")//2
            {
                if (string.IsNullOrWhiteSpace(model.Specialty))
                {
                    ModelState.AddModelError("Specialty", "Vuvedete specialnost");
                }
                var hospitals = await hospitalService.GetAllHospitalsAsync();

                if (!hospitals.Any(h => h.Id == model.HospitalId))
                {
                    ModelState.AddModelError("HospitalId", "Izberete bolnica");
                }
            }
            if (!ModelState.IsValid)
            {
                await PopulateRegisterDropdowns();//3
                return View(model);
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber=model.PhoneNumber//4
                
            };

            var result=await userManager.CreateAsync(user,model.Password);

            if(result.Succeeded)
            {
                var roleResult = await userManager.AddToRoleAsync(user, model.Role);//5

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Role assignment failed!");
                }

                if (model.Role == "Doctor")
                {
                    var doctor = new Doctor
                    {
                        UserId=user.Id,
                        FirstName=model.FirstName,
                        LastName=model.LastName,
                        Email=model.Email,
                        PhoneNumber=model.PhoneNumber,
                        Specialty=model.Specialty,
                        HospitalId=model.HospitalId!.Value,//!!
                        IsAccepted=false
                    };
                    await doctorService.AddDoctorAsync(doctor);
                }
                else
                {
                    var patient = new Patient
                    {
                        UserId = user.Id,
                        FirstName = model.FirstName,
                        LastName = model.LastName,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber
                    };
                    await patientService.AddPatientAsync(patient);
                }

                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
