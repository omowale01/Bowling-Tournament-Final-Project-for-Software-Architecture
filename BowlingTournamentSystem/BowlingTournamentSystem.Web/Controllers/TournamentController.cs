using Microsoft.AspNetCore.Mvc;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Services;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.App.ViewModels;
using BowlingTournamentSystem.Web.Models.ViewModels;

namespace BowlingTournamentSystem.Web.Controllers;

public class TournamentController : Controller
{
    private readonly ITournamentService _tournamentService;
    private readonly ITournamentRepository _tournamentRepository;
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IRegistrationService _registrationService;
    private readonly IGetTournamentListQuery _getTournamentListQuery;
    private readonly IGetTournamentDetailsQuery _getTournamentDetailsQuery;
    private readonly IGetTournamentTeamsQuery _getTournamentTeamsQuery;
    private readonly IGetRegistrationsListQuery _getRegistrationsListQuery;
    private readonly IGetTournamentSummaryQuery _getTournamentSummaryQuery;

    public TournamentController(
        ITournamentService tournamentService,
        ITournamentRepository tournamentRepository,
        IRegistrationRepository registrationRepository,
        IRegistrationService registrationService,
        IGetTournamentListQuery getTournamentListQuery,
        IGetTournamentDetailsQuery getTournamentDetailsQuery,
        IGetTournamentTeamsQuery getTournamentTeamsQuery,
        IGetRegistrationsListQuery getRegistrationsListQuery,
        IGetTournamentSummaryQuery getTournamentSummaryQuery)
    {
        _tournamentService = tournamentService;
        _tournamentRepository = tournamentRepository;
        _registrationRepository = registrationRepository;
        _registrationService = registrationService;
        _getTournamentListQuery = getTournamentListQuery;
        _getTournamentDetailsQuery = getTournamentDetailsQuery;
        _getTournamentTeamsQuery = getTournamentTeamsQuery;
        _getRegistrationsListQuery = getRegistrationsListQuery;
        _getTournamentSummaryQuery = getTournamentSummaryQuery;
    }

    public async Task<IActionResult> Index()
    {
        var tournaments = await _getTournamentListQuery.ExecuteAsync();
        return View(tournaments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var tournament = await _getTournamentDetailsQuery.ExecuteAsync(id);
        if (tournament == null) return NotFound();
        return View(tournament);
    }

    public IActionResult Create()
    {
        var model = new CreateTournamentViewModel
        {
            TournamentDate = DateTime.Now.AddDays(7),
            RegistrationOpen = true,
            DivisionCapacities = new List<DivisionCapacityInput>()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTournamentViewModel model)
    {
        if (ModelState.IsValid)
        {
            var divisionCapacities = model.DivisionCapacities
                .Where(d => !string.IsNullOrWhiteSpace(d.DivisionName) && d.Capacity > 0)
                .ToDictionary(d => d.DivisionName, d => d.Capacity);

            var result = await _tournamentService.CreateTournamentAsync(
                model.Name, model.TournamentDate, model.Location, model.Capacity, divisionCapacities);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Message);
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(id);
        if (tournament == null) return NotFound();

        var model = new EditTournamentViewModel
        {
            TournamentId = tournament.TournamentId,
            Name = tournament.Name,
            TournamentDate = tournament.TournamentDate,
            Location = tournament.Location,
            Capacity = tournament.Capacity,
            RegistrationOpen = tournament.RegistrationOpen,
            DivisionCapacities = tournament.DivisionCapacities.Select(d => new DivisionCapacityInput
            {
                DivisionName = d.DivisionName,
                Capacity = d.Capacity
            }).ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTournamentViewModel model)
    {
        if (id != model.TournamentId) return NotFound();

        if (ModelState.IsValid)
        {
            var divisionCapacities = model.DivisionCapacities
                .Where(d => !string.IsNullOrWhiteSpace(d.DivisionName) && d.Capacity > 0)
                .ToDictionary(d => d.DivisionName, d => d.Capacity);

            var result = await _tournamentService.UpdateTournamentAsync(
                model.TournamentId, model.Name, model.TournamentDate, model.Location,
                model.Capacity, model.RegistrationOpen, divisionCapacities);

            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id = model.TournamentId });
            }
            ModelState.AddModelError("", result.Message);
        }
        return View(model);
    }

    public async Task<IActionResult> Registrations(int id)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(id);
        if (tournament == null) return NotFound();

        var registrations = await _getRegistrationsListQuery.ExecuteAsync(id);
        ViewData["TournamentName"] = tournament.Name;
        ViewData["TournamentId"] = id;
        return View(registrations);
    }

    public async Task<IActionResult> Summary(int id)
    {
        var summary = await _getTournamentSummaryQuery.ExecuteAsync(id);
        if (summary == null) return NotFound();
        return View(summary);
    }

    public async Task<IActionResult> Waitlist(int id)
    {
        var tournament = await _tournamentRepository.GetByIdAsync(id);
        if (tournament == null) return NotFound();

        var waitlist = await _registrationRepository.GetWaitlistByTournamentAsync(id);
        ViewData["TournamentName"] = tournament.Name;
        ViewData["TournamentId"] = id;
        return View(waitlist);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelRegistration(int registrationId, int tournamentId)
    {
        var result = await _registrationService.CancelRegistrationAsync(registrationId);
        if (result.IsSuccess)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Registrations), new { id = tournamentId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmRegistration(int registrationId, int tournamentId)
    {
        var result = await _registrationService.ConfirmRegistrationAsync(registrationId);
        if (result.IsSuccess)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Registrations), new { id = tournamentId });
    }
}