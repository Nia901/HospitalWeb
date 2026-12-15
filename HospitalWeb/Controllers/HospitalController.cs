using Data_Hospital;
using Data_Hospital.Entities;
using Hospital_Manager.Core.Interfaces;
using HospitalWeb.Models;
using HospitalWeb.ViewModels.Hospital;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalWeb.Controllers
{
    [Authorize]
    public class HospitalController : Controller
    {
        private readonly IHospitalService hospitalService;
        public HospitalController(IHospitalService hospitalService)
        {
            this.hospitalService = hospitalService;
        }
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search,int?minBeds,string?sortOrder)
        {
            var hospitals = await hospitalService.GetAllHospitalsAsync(search,minBeds,sortOrder);

            var model = new List<HospitalIndexViewModel>();

            foreach (var item in hospitals)
            {
                model.Add(new HospitalIndexViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Address = item.Address,
                    Email = item.Email,
                    PhoneNumber = item.PhoneNumber,
                    BedsCount = item.BedsCount
                });
            }
            ViewBag.Search = search;
            ViewBag.MinBeds = minBeds;
            ViewBag.SortOrder = sortOrder;
            return View(model);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var hospital = await hospitalService.GetHospitalByIdAsync(id);

            if(hospital == null)
            {
                return NotFound();
            }

            var model = new HospitalDetailsViewModel
            {
                Id = hospital.Id,
                Name=hospital.Name,
                Address = hospital.Address,
                Email = hospital.Email,
                PhoneNumber=hospital.PhoneNumber,
                BedsCount=hospital.BedsCount,
                CreatedOn=hospital.CreatedOn
            };
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(HospitalCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var hospital = new Data_Hospital.Entities.Hospital
                {
                    Name = model.Name,
                    Address = model.Address,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    BedsCount = model.BedsCount,
                    CreatedOn = DateTime.Now,
                    IsDeleted = false
                };
                await hospitalService.AddHospitalAsync(hospital);
                return RedirectToAction(nameof(Index));
            }
            
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var hospital = await hospitalService.GetHospitalByIdAsync(id);

            if (hospital == null)
            {
                return NotFound();
            }

            var model = new HospitalEditViewModel
            {
                Id = hospital.Id,
                Name = hospital.Name,
                Address = hospital.Address,
                Email = hospital.Email,
                PhoneNumber = hospital.PhoneNumber,
                BedsCount = hospital.BedsCount
            };
            return View(model);
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id,HospitalEditViewModel model)
        {
            if (id!=model.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var hospital = await hospitalService.GetHospitalByIdAsync(id);

                if (hospital == null)
                {
                    return NotFound();
                }

                hospital.Name = model.Name;
                hospital.Address= model.Address;
                hospital.Email= model.Email;
                hospital.PhoneNumber = model.PhoneNumber;
                hospital.BedsCount = model.BedsCount;
                await hospitalService.UpdateHospitalAsync(hospital);
                return RedirectToAction(nameof(Index));
                
            }
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var hospital = await hospitalService.GetHospitalByIdAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }
            var model = new HospitalDeleteViewModel
            {
                Id = hospital.Id,
                Name = hospital.Name,
            };
            return View(model);
        }
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await hospitalService.DeleteHospitalAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch(InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    } 
}
