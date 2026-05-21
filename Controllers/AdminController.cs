using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Enums;
using TicketSystem.Models;
using TicketSystem.ViewModels;

namespace TicketSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var allTickets = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Replies)
                .ToListAsync();

            var allUsers = await _userManager.Users.ToListAsync();
            var agents = await _userManager.GetUsersInRoleAsync("SupportAgent");

            var vm = new AdminDashboardViewModel
            {
                TotalTickets = allTickets.Count,
                OpenTickets = allTickets.Count(t => t.Status == TicketStatus.Open),
                InProgressTickets = allTickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedTickets = allTickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedTickets = allTickets.Count(t => t.Status == TicketStatus.Closed),
                TotalUsers = allUsers.Count,
                TotalAgents = agents.Count,
                RecentTickets = allTickets.OrderByDescending(t => t.CreatedAt).Take(10).ToList(),
                CriticalTickets = allTickets
                    .Where(t => t.Priority == TicketPriority.Critical && t.Status != TicketStatus.Closed)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(vm);
        }

        public async Task<IActionResult> AllTickets(
            TicketStatus? status = null,
            TicketPriority? priority = null,
            TicketCategory? category = null,
            string? search = null,
            string? agentId = null)
        {
            var query = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Replies)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            if (category.HasValue)
                query = query.Where(t => t.Category == category.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Title.Contains(search) ||
                                         t.Customer.FullName.Contains(search) ||
                                         t.Description.Contains(search));

            if (!string.IsNullOrWhiteSpace(agentId))
                query = query.Where(t => t.AssignedAgentId == agentId);

            var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
            var allTickets = await _context.Tickets.ToListAsync();

            var vm = new TicketListViewModel
            {
                Tickets = tickets,
                FilterStatus = status,
                FilterPriority = priority,
                FilterCategory = category,
                SearchTerm = search,
                TotalCount = allTickets.Count,
                OpenCount = allTickets.Count(t => t.Status == TicketStatus.Open),
                InProgressCount = allTickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedCount = allTickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedCount = allTickets.Count(t => t.Status == TicketStatus.Closed)
            };

            var agents = await _userManager.GetUsersInRoleAsync("SupportAgent");
            ViewBag.Agents = agents.ToList();
            ViewBag.SelectedAgentId = agentId;

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignAgent(AssignAgentViewModel model)
        {
            var ticket = await _context.Tickets.FindAsync(model.TicketId);
            if (ticket == null) return NotFound();

            ticket.AssignedAgentId = model.AgentId;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (ticket.Status == TicketStatus.Open)
                ticket.Status = TicketStatus.InProgress;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Talep basariyla atandi.";
            return RedirectToAction("Detail", "Ticket", new { id = model.TicketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Replies)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Talep silindi.";
            return RedirectToAction(nameof(AllTickets));
        }

        public async Task<IActionResult> Users()
        {
            var allUsers = await _userManager.Users.ToListAsync();
            var userRoles = new Dictionary<string, string>();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles.FirstOrDefault() ?? "Customer";
            }

            ViewBag.UserRoles = userRoles;
            return View(allUsers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeUserRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);

            TempData["Success"] = $"{user.FullName} kullanicisinin rolu '{newRole}' olarak guncellendi.";
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser?.Id == userId)
            {
                TempData["Error"] = "Kendinizi silemezsiniz.";
                return RedirectToAction(nameof(Users));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            await _userManager.DeleteAsync(user);
            TempData["Success"] = "Kullanici silindi.";
            return RedirectToAction(nameof(Users));
        }
    }
}
