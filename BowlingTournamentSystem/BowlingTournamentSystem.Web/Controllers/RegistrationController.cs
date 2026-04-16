using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Services;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Queries;
using BowlingTournamentSystem.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BowlingTournamentSystem.Web.Controllers;

public class RegistrationController : Controller
{
    private readonly IRegistrationService _registrationService;
    private readonly ITeamRepository _teamRepository;
    private readonly ITournamentRepository _tournamentRepository;
    private readonly IGetTournamentListQuery _getTournamentListQuery;
    private readonly AppDbContext _context;

    public RegistrationController(
        IRegistrationService registrationService,
        ITeamRepository teamRepository,
        ITournamentRepository tournamentRepository,
        IGetTournamentListQuery getTournamentListQuery,
        AppDbContext context)
    {
        _registrationService = registrationService;
        _teamRepository = teamRepository;
        _tournamentRepository = tournamentRepository;
        _getTournamentListQuery = getTournamentListQuery;
        _context = context;
    }

    public async Task<IActionResult> Register()
    {
        var tournaments = await _getTournamentListQuery.ExecuteAsync();
        var teams = await _teamRepository.GetAllAsync();

        var model = new RegisterTeamViewModel
        {
            Tournaments = tournaments.Select(t => new SelectListItem
            {
                Value = t.TournamentId.ToString(),
                Text = $"{t.Name} - {t.DisplayDate} ({(t.RegistrationOpen ? "Open" : "Closed")})"
            }).ToList(),
            Teams = teams.Select(t => new SelectListItem
            {
                Value = t.TeamId.ToString(),
                Text = $"{t.TeamName} (Players: {t.PlayerCount}/4)"
            }).ToList(),
            Divisions = new List<SelectListItem>()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetDivisions(int tournamentId)
    {
        var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(tournamentId);
        if (tournament == null) return Json(new List<object>());

        var divisions = tournament.DivisionCapacities.Select(d => new
        {
            value = d.DivisionName,
            text = $"{d.DivisionName} (Capacity: {d.Capacity})"
        });

        return Json(divisions);
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterTeamViewModel model)
    {
        if (!model.TournamentId.HasValue || !model.TeamId.HasValue || string.IsNullOrWhiteSpace(model.SelectedDivision))
        {
            model.Message = "Please select a tournament, a team, and a division.";
            await LoadDropdowns(model);
            return View(model);
        }

        var result = await _registrationService.RegisterTeamForTournamentAsync(
            model.TeamId.Value,
            model.TournamentId.Value,
            model.SelectedDivision,
            DateTime.UtcNow);

        model.IsSuccess = result.IsSuccess;
        model.Message = result.Message;
        model.RegistrationId = result.RegistrationId;

        await LoadDropdowns(model);
        return View(model);
    }

    private async Task LoadDropdowns(RegisterTeamViewModel model)
    {
        var tournaments = await _getTournamentListQuery.ExecuteAsync();
        var teams = await _teamRepository.GetAllAsync();

        model.Tournaments = tournaments.Select(t => new SelectListItem
        {
            Value = t.TournamentId.ToString(),
            Text = $"{t.Name} - {t.DisplayDate} ({(t.RegistrationOpen ? "Open" : "Closed")})",
            Selected = t.TournamentId == model.TournamentId
        }).ToList();

        model.Teams = teams.Select(t => new SelectListItem
        {
            Value = t.TeamId.ToString(),
            Text = $"{t.TeamName} (Players: {t.PlayerCount}/4)",
            Selected = t.TeamId == model.TeamId
        }).ToList();

        if (model.TournamentId.HasValue)
        {
            var tournament = await _tournamentRepository.GetTournamentWithDivisionsAsync(model.TournamentId.Value);
            if (tournament != null)
            {
                model.Divisions = tournament.DivisionCapacities.Select(d => new SelectListItem
                {
                    Value = d.DivisionName,
                    Text = $"{d.DivisionName} (Capacity: {d.Capacity})",
                    Selected = d.DivisionName == model.SelectedDivision
                }).ToList();
            }
        }
    }
}