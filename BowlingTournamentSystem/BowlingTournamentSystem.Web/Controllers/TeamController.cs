using Microsoft.AspNetCore.Mvc;
using BowlingTournamentSystem.App.Domain.Entities;
using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Services;
using BowlingTournamentSystem.Web.Models.ViewModels;

namespace BowlingTournamentSystem.Web.Controllers;

public class TeamController : Controller
{
    private readonly ITeamService _teamService;
    private readonly ITeamRepository _teamRepository;

    public TeamController(ITeamService teamService, ITeamRepository teamRepository)
    {
        _teamService = teamService;
        _teamRepository = teamRepository;
    }

    public async Task<IActionResult> Index()
    {
        var teams = await _teamRepository.GetAllAsync();
        return View(teams);
    }

    public async Task<IActionResult> Details(int id)
    {
        var team = await _teamRepository.GetTeamWithPlayersAsync(id);
        if (team == null) return NotFound();

        var paymentStatus = await _teamService.GetTeamPaymentStatusAsync(id);
        ViewData["PaymentStatus"] = paymentStatus?.ToString() ?? "Unpaid";
        return View(team);
    }

    public IActionResult Create()
    {
        return View(new CreateTeamViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTeamViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _teamService.CreateTeamAsync(model.TeamName, model.DivisionId);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id = result.TeamId });
            }
            model.Message = result.Message;
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null) return NotFound();

        var model = new EditTeamViewModel
        {
            TeamId = team.TeamId,
            TeamName = team.TeamName,
            DivisionId = team.DivisionId
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditTeamViewModel model)
    {
        if (id != model.TeamId) return NotFound();

        if (ModelState.IsValid)
        {
            var team = await _teamRepository.GetByIdAsync(id);
            if (team == null) return NotFound();

            team.TeamName = model.TeamName;
            team.DivisionId = model.DivisionId;
            team.UpdatedAt = DateTime.UtcNow;
            await _teamRepository.UpdateAsync(team);

            TempData["SuccessMessage"] = "Team updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(model);
    }

    public async Task<IActionResult> AddPlayer(int id)
    {
        var team = await _teamRepository.GetByIdAsync(id);
        if (team == null) return NotFound();

        var model = new AddPlayerViewModel { TeamId = id };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddPlayer(AddPlayerViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _teamService.AddPlayerToTeamAsync(model.TeamId, model.PlayerName, model.Email, model.City, model.Province);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id = model.TeamId });
            }
            model.Message = result.Message;
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> RemovePlayer(int teamId, int playerId)
    {
        var result = await _teamService.RemovePlayerFromTeamAsync(teamId, playerId);
        if (result.IsSuccess)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = teamId });
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        var result = await _teamService.MarkTeamAsPaidAsync(id);
        if (result.IsSuccess)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsUnpaid(int id)
    {
        var result = await _teamService.MarkTeamAsUnpaidAsync(id);
        if (result.IsSuccess)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }
}