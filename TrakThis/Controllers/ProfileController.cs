using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrakThis.Models;

namespace TrakThis.Controllers;

public class ProfileController : Controller
{

    private readonly AppDbContext context;

    public ProfileController(AppDbContext Context)
    {
        context = Context;
    }
    public async Task<IActionResult> Index()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int userId = int.Parse(userIdString);
        var user = await context.SiteUsers.FindAsync(userId);
        if (user == null)
            return Unauthorized();

        var lists = await context.Lists
        .Include(l => l.Owner) // Ensure Owner is loaded
        .Where(l => l.Owner.Id == user.Id)
        .ToListAsync();

        return View(lists);
    }
}