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
    [Authorize]
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---- CUSTOMER ACTIONS ----

        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyTickets(
            TicketStatus? status = null,
            TicketPriority? priority = null,
            TicketCategory? category = null,
            string? search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var query = _context.Tickets
                .Where(t => t.CustomerId == user.Id)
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
                query = query.Where(t => t.Title.Contains(search) || t.Description.Contains(search));

            var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
            var allUserTickets = await _context.Tickets.Where(t => t.CustomerId == user.Id).ToListAsync();

            var vm = new TicketListViewModel
            {
                Tickets = tickets,
                FilterStatus = status,
                FilterPriority = priority,
                FilterCategory = category,
                SearchTerm = search,
                TotalCount = allUserTickets.Count,
                OpenCount = allUserTickets.Count(t => t.Status == TicketStatus.Open),
                InProgressCount = allUserTickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedCount = allUserTickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedCount = allUserTickets.Count(t => t.Status == TicketStatus.Closed)
            };

            return View(vm);
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTicketViewModel());
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                Category = model.Category,
                CustomerId = user.Id,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Destek talebiniz basariyla olusturuldu. En kisa surede size donecegiz.";
            return RedirectToAction(nameof(MyTickets));
        }

        // ---- SHARED DETAIL (Customer + Agent) ----

        public async Task<IActionResult> Detail(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);
            var isAgent = roles.Contains("SupportAgent");
            var isAdmin = roles.Contains("Admin");
            var isCustomer = roles.Contains("Customer");

            var ticket = await _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Replies)
                    .ThenInclude(r => r.Author)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            if (isCustomer && ticket.CustomerId != user.Id)
                return Forbid();

            var agents = new List<ApplicationUser>();
            if (isAdmin)
            {
                var agentUsers = await _userManager.GetUsersInRoleAsync("SupportAgent");
                agents = agentUsers.ToList();
            }

            var vm = new TicketDetailViewModel
            {
                Ticket = ticket,
                Replies = ticket.Replies.OrderBy(r => r.CreatedAt).ToList(),
                ReplyForm = new AddReplyViewModel { TicketId = id },
                IsAgent = isAgent,
                IsAdmin = isAdmin,
                AvailableAgents = agents
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReply(AddReplyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Mesaj bos birakilamaz.";
                return RedirectToAction(nameof(Detail), new { id = model.TicketId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var roles = await _userManager.GetRolesAsync(user);
            var isAgent = roles.Contains("SupportAgent") || roles.Contains("Admin");

            var ticket = await _context.Tickets.FindAsync(model.TicketId);
            if (ticket == null) return NotFound();

            if (ticket.Status == TicketStatus.Closed)
            {
                TempData["Error"] = "Kapali taleplere cevap eklenemez.";
                return RedirectToAction(nameof(Detail), new { id = model.TicketId });
            }

            var reply = new TicketReply
            {
                Message = model.Message,
                TicketId = model.TicketId,
                AuthorId = user.Id,
                IsAgentReply = isAgent,
                CreatedAt = DateTime.UtcNow
            };

            _context.TicketReplies.Add(reply);

            if (isAgent && ticket.Status == TicketStatus.Open)
            {
                ticket.Status = TicketStatus.InProgress;
                ticket.UpdatedAt = DateTime.UtcNow;

                if (ticket.AssignedAgentId == null)
                    ticket.AssignedAgentId = user.Id;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Mesajiniz basariyla eklendi.";
            return RedirectToAction(nameof(Detail), new { id = model.TicketId });
        }

        // ---- AGENT ACTIONS ----

        [Authorize(Roles = "SupportAgent,Admin")]
        public async Task<IActionResult> AgentDashboard(
            TicketStatus? status = null,
            TicketPriority? priority = null,
            TicketCategory? category = null,
            string? search = null,
            bool myOnly = false)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var query = _context.Tickets
                .Include(t => t.Customer)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Replies)
                .AsQueryable();

            if (myOnly)
                query = query.Where(t => t.AssignedAgentId == user.Id);

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);
            else
                query = query.Where(t => t.Status != TicketStatus.Closed);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            if (category.HasValue)
                query = query.Where(t => t.Category == category.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.Title.Contains(search) || t.Customer.FullName.Contains(search));

            var tickets = await query.OrderBy(t => t.Priority == TicketPriority.Critical ? 0 :
                                                    t.Priority == TicketPriority.High ? 1 :
                                                    t.Priority == TicketPriority.Medium ? 2 : 3)
                                     .ThenByDescending(t => t.CreatedAt)
                                     .ToListAsync();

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

            ViewBag.MyOnly = myOnly;
            return View(vm);
        }

        [Authorize(Roles = "SupportAgent,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(UpdateStatusViewModel model)
        {
            var ticket = await _context.Tickets.FindAsync(model.TicketId);
            if (ticket == null) return NotFound();

            ticket.Status = model.Status;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (model.Status == TicketStatus.Closed || model.Status == TicketStatus.Resolved)
                ticket.ClosedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Talep durumu guncellendi.";
            return RedirectToAction(nameof(Detail), new { id = model.TicketId });
        }

        [Authorize(Roles = "SupportAgent,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignToMe(int ticketId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null) return NotFound();

            ticket.AssignedAgentId = user.Id;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (ticket.Status == TicketStatus.Open)
                ticket.Status = TicketStatus.InProgress;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Talep size atandi.";
            return RedirectToAction(nameof(Detail), new { id = ticketId });
        }
    }
}
