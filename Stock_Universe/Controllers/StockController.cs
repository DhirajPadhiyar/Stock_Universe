using Microsoft.EntityFrameworkCore;
using Stock_Universe.Data;
using Stock_Universe.Models;
using Microsoft.AspNetCore.Mvc;

namespace Stock_Universe.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StockController> _logger;

        public StockController(ApplicationDbContext context, ILogger<StockController> logger)
        {
            _context = context;
            _logger = logger;
        }

        //Get Stock
        public async Task<IActionResult> Index()
        {
            return View(await _context.Stocks.ToListAsync());
        }

        //Get Stock Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Stock stock)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(stock);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
                return View(stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating stock.");

                ModelState.AddModelError("", "Something went wrong while saving stock.");

                return View(stock);
            }
        }

        // Edit Stock
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var stock = await _context.Stocks.FindAsync(id);

            if (stock == null)
                return NotFound();

            return View(stock);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Stock stock)
        {
            if (id != stock.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stock);

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Stock updated successfully.";

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while updating stock.");

                    TempData["ErrorMessage"] = "Something went wrong.";

                    return View(stock);
                }
            }

            return View(stock);
        }

        //stock details page
        public async Task<IActionResult> Details(int? id)
        {
            if (id==null)
                return NotFound();
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.Id == id);

            if(stock==null)
                return NotFound();
            return View(stock);
        }
    }
}
