using Microsoft.AspNetCore.Mvc;
using System;
using ContractMonthlyClaimSystemMVC.Models;
using ContractMonthlyClaimSystemMVC.Data;

namespace ContractMonthlyClaimSystemMVC.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ClaimsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment; 
        }
        public IActionResult Create()
        {
            var model = new Claim { LecturerId = User.Identity.Name ?? "" };
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Claim claim, IFormFile? SupportingDocument)
        {
            if (ModelState.IsValid) return View(claim);
            try
            {
                if (SupportingDocument == null && SupportingDocument.Length >0)
                {
                   var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                        var fileName = Path.GetFileName(SupportingDocument.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            SupportingDocument.CopyTo(fileStream);
                        }
                        claim.SupportingDocumentPath = "/uploads/" + fileName;
                    }

                    claim.Status = ClaimStatus.Pending;
                    claim.SubmittedAt = DateTime.Now;

                    _context.Claims.Add(claim);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Claim submitted successfully.";
                    return RedirectToAction(nameof(Success));
                }

                return View(claim);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while submitting the claim: " + ex.Message);
                return View(claim);
            }
        }
        public IActionResult Success()
        {
            return View();
        }
    }
}
