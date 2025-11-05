using Authnetication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Auth.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // ROLE-BASED AUTHORIZATION EXAMPLES

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            ViewBag.Message = "Welcome Admin! This page is only accessible to users with Admin role.";
            return View("AuthDemo");
        }

        [Authorize(Roles = "Admin,Manager")]
        public IActionResult AdminOrManager()
        {
            ViewBag.Message = "Welcome! This page is accessible to Admin or Manager roles.";
            return View("AuthDemo");
        }

        [Authorize(Roles = "User")]
        public IActionResult UserOnly()
        {
            ViewBag.Message = "Welcome User! This page is only accessible to users with User role.";
            return View("AuthDemo");
        }

        // POLICY-BASED AUTHORIZATION EXAMPLES

        [Authorize(Policy = "AdminOnly")]
        public IActionResult AdminPolicy()
        {
            ViewBag.Message = "This page uses AdminOnly policy (requires Admin role).";
            return View("AuthDemo");
        }

        [Authorize(Policy = "AdminOrManager")]
        public IActionResult ManagerArea()
        {
            ViewBag.Message = "This page uses AdminOrManager policy.";
            return View("AuthDemo");
        }

        [Authorize(Policy = "CanEdit")]
        public IActionResult EditPage()
        {
            ViewBag.Message = "This page requires 'CanEdit' policy (Permission=Edit claim).";
            return View("AuthDemo");
        }

        [Authorize(Policy = "CanDelete")]
        public IActionResult DeletePage()
        {
            ViewBag.Message = "This page requires 'CanDelete' policy (Permission=Delete claim).";
            return View("AuthDemo");
        }

        [Authorize(Policy = "AdvancedUser")]
        public IActionResult PremiumContent()
        {
            ViewBag.Message = "This page requires AdvancedUser policy (User role + Premium subscription claim).";
            return View("AuthDemo");
        }

        // CLAIMS-BASED AUTHORIZATION EXAMPLES

        [Authorize]
        public IActionResult ClaimsInfo()
        {
            // Display user claims
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            ViewBag.Claims = claims;
            ViewBag.Message = "Your Claims Information";
            return View("ClaimsDemo");
        }

        [Authorize]
        public IActionResult CheckClaim()
        {
            // Check for specific claim
            if (User.HasClaim("Permission", "Edit"))
            {
                ViewBag.Message = "You have Edit permission claim!";
            }
            else
            {
                ViewBag.Message = "You don't have Edit permission claim.";
            }
            return View("AuthDemo");
        }

        // DEMONSTRATION PAGE (no authorization required)

        public IActionResult AuthDemo()
        {
            ViewBag.IsAuthenticated = User.Identity.IsAuthenticated;
            ViewBag.Username = User.Identity.Name ?? "Guest";

            if (User.Identity.IsAuthenticated)
            {
                ViewBag.Roles = string.Join(", ", User.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value));

                ViewBag.Claims = User.Claims
                    .Where(c => c.Type != ClaimTypes.Role)
                    .Select(c => $"{c.Type}: {c.Value}")
                    .ToList();
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
