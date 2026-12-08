using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BloodDonationApp.Application.DTOs;
using BloodDonationApp.Application.Interfaces;
using BloodDonationApp.Core.Interfaces;
using BloodDonationApp.Filters;
using BloodDonationApp.Helpers;
using BloodDonationApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloodDonationApp.Controllers
{
    [AuthFilter(RequiredRole = "BloodBank")]
    public class BloodBankController : Controller
    {
        private readonly IBloodInventoryService _bloodInventoryService;
        private readonly IBloodInventoryRepository _bloodInventoryRepository;
        private readonly IRepository<DonationRecord> _donationRecordRepository;
        private readonly IDonorRepository _donorRepository;
        private readonly IBloodRequestRepository _bloodRequestRepository;
        private readonly IBloodRequestService _bloodRequestService;
        private readonly IMapper _mapper;

        public BloodBankController(
            IBloodInventoryService bloodInventoryService,
            IBloodInventoryRepository bloodInventoryRepository,
            IRepository<DonationRecord> donationRecordRepository,
            IDonorRepository donorRepository,
            IBloodRequestRepository bloodRequestRepository,
            IBloodRequestService bloodRequestService,
            IMapper mapper)
        {
            _bloodInventoryService = bloodInventoryService;
            _bloodInventoryRepository = bloodInventoryRepository;
            _donationRecordRepository = donationRecordRepository;
            _donorRepository = donorRepository;
            _bloodRequestRepository = bloodRequestRepository;
            _bloodRequestService = bloodRequestService;
            _mapper = mapper;
        }

        // GET: BloodBank/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var inventoryDtos = await _bloodInventoryService.GetAllInventoryAsync();
            var inventory = _mapper.Map<List<BloodInventory>>(inventoryDtos);

            var donations = (await _donationRecordRepository.GetAllAsync()).ToList();

            ViewBag.TotalInventoryUnits = inventory.Sum(i => i.UnitsAvailable);
            ViewBag.LowStockCount = inventory.Count(i => i.UnitsAvailable < 5);
            ViewBag.PendingDonationsCount = donations.Count(d => d.Status == "Pending");
            ViewBag.CompletedDonationsCount = donations.Count(d => d.Status == "Completed");

            var recentDonations = donations
                .OrderByDescending(d => d.DonationDate)
                .Take(5)
                .ToList();

            ViewBag.Inventory = inventory;
            return View(recentDonations);
        }

        // GET: BloodBank/Inventory
        public async Task<IActionResult> Inventory()
        {
            var inventoryDtos = await _bloodInventoryService.GetAllInventoryAsync();
            var inventory = _mapper.Map<List<BloodInventory>>(inventoryDtos);
            return View(inventory);
        }

        // POST: BloodBank/UpdateStock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int id, int units)
        {
            if (units < 0)
            {
                TempData["ErrorMessage"] = "Units cannot be negative.";
                return RedirectToAction(nameof(Inventory));
            }

            var result = await _bloodInventoryService.UpdateInventoryStockAsync(id, units);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = "Failed to update blood stock.";
                return RedirectToAction(nameof(Inventory));
            }

            AuditService.LogAction(
                null,
                HttpContext,
                "UpdateInventory",
                "BloodInventory",
                id,
                $"Updated stock for {result.BloodType} from {result.OldUnits} to {units} units."
            );

            TempData["SuccessMessage"] = $"Stock for {result.BloodType} successfully updated to {units} units.";
            return RedirectToAction(nameof(Inventory));
        }

        // GET: BloodBank/Donations
        public async Task<IActionResult> Donations(string? status)
        {
            var donations = (await _donationRecordRepository.GetAllAsync()).ToList();

            if (!string.IsNullOrEmpty(status))
            {
                donations = donations.Where(d => string.Equals(d.Status, status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ViewBag.SelectedStatus = status;

            // Load donor details for records
            var donors = (await _donorRepository.GetAllAsync()).ToDictionary(d => d.Id);
            foreach (var d in donations)
            {
                if (donors.TryGetValue(d.DonorId, out var donor))
                {
                    d.Donor = donor;
                }
            }

            return View(donations.OrderByDescending(d => d.DonationDate).ToList());
        }

        // POST: BloodBank/ConfirmDonation
        // BloodBank users can update inventory and confirm a donation, which updates the DonationRecord and BloodInventory.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDonation(int id)
        {
            var donation = await _donationRecordRepository.GetByIdAsync(id);
            if (donation == null)
            {
                TempData["ErrorMessage"] = "Donation record not found.";
                return RedirectToAction(nameof(Donations));
            }

            if (donation.Status == "Completed")
            {
                TempData["ErrorMessage"] = $"Donation #{id} has already been confirmed.";
                return RedirectToAction(nameof(Donations));
            }

            // 1. Update DonationRecord status
            donation.Status = "Completed";
            _donationRecordRepository.Update(donation);
            await _donationRecordRepository.SaveChangesAsync();

            // 2. Update BloodInventory: Add donated units to available stock
            var normalizedBt = donation.BloodType.Trim().ToUpper().Replace(" ", "+");
            var allInventory = await _bloodInventoryRepository.GetAllAsync();
            var inventoryItem = allInventory.FirstOrDefault(i => i.BloodType.Trim().ToUpper() == normalizedBt);

            if (inventoryItem != null)
            {
                inventoryItem.UnitsAvailable += donation.Units;
                inventoryItem.LastUpdated = DateTime.Now;
                _bloodInventoryRepository.Update(inventoryItem);
                await _bloodInventoryRepository.SaveChangesAsync();
                _bloodInventoryService.ClearInventoryCache();
            }

            // 3. Update Donor stats
            var donor = await _donorRepository.GetByIdAsync(donation.DonorId);
            if (donor != null)
            {
                donor.LastDonationDate = DateTime.Today;
                donor.TotalDonations += 1;
                donor.RewardPoints += donation.Units * 50;
                donor.LifetimePoints += donation.Units * 50;
                _donorRepository.Update(donor);
                await _donorRepository.SaveChangesAsync();
            }

            // 4. If there's an active Matched blood request for this donor/hospital, mark it fulfilled
            var matchedRequests = await _bloodRequestRepository.GetBloodRequestsWithFulfilledDonorAsync();
            var matchedReq = matchedRequests.FirstOrDefault(r => 
                r.FulfilledBy == donation.DonorId && 
                r.Status == RequestStatus.Matched);

            if (matchedReq != null)
            {
                try
                {
                    await _bloodRequestService.UpdateStatusAsync(matchedReq.Id, RequestStatus.Fulfilled, $"Donation #{donation.Id} confirmed by blood bank");
                }
                catch (Exception ex)
                {
                    Serilog.Log.Warning(ex, "Could not auto-fulfill request #{RequestId}", matchedReq.Id);
                }
            }

            // 5. Write audit log
            AuditService.LogAction(
                null,
                HttpContext,
                "ConfirmDonation",
                "DonationRecord",
                donation.Id,
                $"Confirmed donation #{donation.Id} of {donation.Units} unit(s) of {donation.BloodType} by Donor #{donation.DonorId}. Blood inventory updated."
            );

            TempData["SuccessMessage"] = $"Donation #{donation.Id} has been confirmed! Inventory updated for {donation.BloodType} (+{donation.Units} units).";
            return RedirectToAction(nameof(Donations));
        }

        // GET: BloodBank/RecordDonation
        [HttpGet]
        public async Task<IActionResult> RecordDonation()
        {
            var donors = (await _donorRepository.GetAllAsync()).OrderBy(d => d.Name).ToList();
            ViewBag.Donors = donors;

            var model = new DonationRecord
            {
                DonationDate = DateTime.Today,
                Units = 1,
                Hospital = HttpContext.Session.GetString("BloodBankName") ?? "Blood Bank Center",
                City = "Local Center",
                Status = "Pending"
            };

            return View(model);
        }

        // POST: BloodBank/RecordDonation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordDonation(DonationRecord model, bool autoConfirm = true)
        {
            var donor = await _donorRepository.GetByIdAsync(model.DonorId);
            if (donor == null)
            {
                ModelState.AddModelError("DonorId", "Please select a valid donor.");
            }
            else
            {
                model.BloodType = donor.BloodType;
            }

            if (ModelState.IsValid)
            {
                model.Status = "Pending";
                await _donationRecordRepository.AddAsync(model);
                await _donationRecordRepository.SaveChangesAsync();

                if (autoConfirm)
                {
                    return await ConfirmDonation(model.Id);
                }

                TempData["SuccessMessage"] = $"Donation record #{model.Id} created successfully.";
                return RedirectToAction(nameof(Donations));
            }

            var donors = (await _donorRepository.GetAllAsync()).OrderBy(d => d.Name).ToList();
            ViewBag.Donors = donors;
            return View(model);
        }
    }
}
