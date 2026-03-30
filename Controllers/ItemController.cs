using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ItemManager.Data;
using ItemManager.Models;

namespace ItemManager.Controllers
{
    [Authorize]
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            userId = 0;
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out userId);
        }

        // Tree structure view
        public IActionResult Index()
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var rootItems = _context.Items
                .Where(i => i.ParentId == null && i.UserId == userId)
                .Include(i => i.ChildItems)
                // In a real scenario with deep trees, we might need a stored proc or multiple queries,
                // but for simple trees eager loading with lazy loading or recursive queries is used.
                // Since this is just an internship demonstration, we'll fetch all items and build the tree in memory.
                .ToList();
                
            var allItems = _context.Items.Where(i => i.UserId == userId).ToList();
            ViewBag.AllItems = allItems;

            return View(rootItems);
        }

        // Flat List with Search
        public IActionResult List(string searchString)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var items = _context.Items.Where(i => i.UserId == userId);
            if (!string.IsNullOrEmpty(searchString))
            {
                items = items.Where(s => s.Name.Contains(searchString));
            }
            return View(items.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Item item)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            if (ModelState.IsValid)
            {
                item.UserId = userId;
                _context.Items.Add(item);
                _context.SaveChanges();
                return RedirectToAction(nameof(List));
            }
            return View(item);
        }

        public IActionResult Edit(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var item = _context.Items.FirstOrDefault(i => i.Id == id && i.UserId == userId);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(Item item)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            if (ModelState.IsValid)
            {
                var existingItem = _context.Items.FirstOrDefault(i => i.Id == item.Id && i.UserId == userId);
                if (existingItem == null) return NotFound();

                existingItem.Name = item.Name;
                existingItem.Weight = item.Weight;
                _context.SaveChanges();
                return RedirectToAction(nameof(List));
            }
            return View(item);
        }

        public IActionResult Delete(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var item = _context.Items.Include(i => i.ChildItems).FirstOrDefault(i => i.Id == id && i.UserId == userId);
            if (item == null) return NotFound();
            
            if (item.ChildItems.Any(c => c.UserId == userId))
            {
                TempData["ErrorMessage"] = "Cannot delete an item that has children.";
                return RedirectToAction(nameof(List));
            }
            
            _context.Items.Remove(item);
            _context.SaveChanges();
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public IActionResult Process(int id)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var parent = _context.Items.FirstOrDefault(i => i.Id == id && i.UserId == userId);
            if (parent == null) return NotFound();

            var model = new ProcessViewModel
            {
                ParentId = parent.Id,
                ParentName = parent.Name,
                ParentWeight = parent.Weight,
                Children = new List<ChildItemDto> { new ChildItemDto(), new ChildItemDto() } // Default 2 children
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult Process(ProcessViewModel model)
        {
            if (!TryGetCurrentUserId(out var userId)) return Challenge();

            var parent = _context.Items.FirstOrDefault(i => i.Id == model.ParentId && i.UserId == userId);
            if (parent == null) return NotFound();

            if (ModelState.IsValid)
            {
                // CRUCIAL VALIDATION
                decimal sumOfChildrenWeight = model.Children.Sum(c => c.Weight);
                if (sumOfChildrenWeight != parent.Weight)
                {
                    ModelState.AddModelError("", $"Sum of child weights ({sumOfChildrenWeight}) must equal Parent weight ({parent.Weight}).");
                    return View(model);
                }

                // Add children
                foreach (var child in model.Children)
                {
                    _context.Items.Add(new Item
                    {
                        Name = child.Name,
                        Weight = child.Weight,
                        ParentId = parent.Id,
                        UserId = userId
                    });
                }
                
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            
            return View(model);
        }
    }
}
