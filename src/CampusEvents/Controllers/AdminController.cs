using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

[Authorize(Roles = RoleNames.Administrator)]
public class AdminController : Controller
{
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public AdminController(ApplicationDbContext context, TimeProvider timeProvider)
	{
		_context = context;
		_timeProvider = timeProvider;
	}

	[HttpGet]
	public IActionResult Index() => View();

	[HttpGet]
	public async Task<IActionResult> Events(int page = 1, int pageSize = 10)
	{
	    if (pageSize is not (10 or 25 or 50)) return BadRequest("Choose 10, 25, or 50.");
	    var query = _context.Events.AsNoTracking().Include(e => e.Category).Include(e => e.Organizer);
	    var count = await query.CountAsync();
	    var pages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
	    page = Math.Clamp(page, 1, pages);
	    ViewBag.Page = page; ViewBag.PageSize = pageSize; ViewBag.Pages = pages; ViewBag.TotalCount = count;
	    return View(await query.OrderBy(e => e.StartDateTime).ThenBy(e => e.Id).Skip((page-1)*pageSize).Take(pageSize).ToListAsync());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> CancelEvent(int id)
	{
		await using var transaction = await _context.Database.BeginTransactionAsync();
		var eventItem = await _context.Events.FromSqlInterpolated($"SELECT * FROM [Events] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id}").SingleOrDefaultAsync();

		if (eventItem is null)
		{
			return NotFound();
		}

		if (eventItem.Status != EventStatus.Published)
		{
			TempData["ErrorMessage"] = "Only a Published Event can be cancelled.";
			return RedirectToAction(nameof(Events));
		}

		if (eventItem.StartDateTime <= _timeProvider.GetLocalNow().DateTime)
		{
			TempData["ErrorMessage"] = "A Published Event can be cancelled only before it starts.";
			return RedirectToAction(nameof(Events));
		}

		eventItem.Status = EventStatus.Cancelled;
		await _context.SaveChangesAsync();
		await transaction.CommitAsync();
		TempData["StatusMessage"] = $"{eventItem.Title} was cancelled by an Administrator.";
		return RedirectToAction(nameof(Events));
	}
}
