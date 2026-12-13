
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using GestionRestaurant.Models;
    using GestionRestaurant.Data;
    using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Gerant")]
public class TableRestaurantsController : Controller
    {
        private readonly RestaurantContext _context;

        public TableRestaurantsController(RestaurantContext context)
        {
            _context = context;
        }

        // GET: TABLERESTAURANTS
        public async Task<IActionResult> Index()    
        {
            return View(await _context.TablesRestaurant.ToListAsync());
        }

        // GET: TABLERESTAURANTS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.TablesRestaurant
                .FirstOrDefaultAsync(m => m.IdTable == id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }

            return View(tablerestaurant);
        }

        // GET: TABLERESTAURANTS/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TABLERESTAURANTS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTable,NumeroTable,Capacite,EstActive")] TableRestaurant tablerestaurant)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tablerestaurant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tablerestaurant);
        }

        // GET: TABLERESTAURANTS/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.TablesRestaurant.FindAsync(id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }
            return View(tablerestaurant);
        }

        // POST: TABLERESTAURANTS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? idtable, [Bind("IdTable,NumeroTable,Capacite,EstActive")] TableRestaurant tablerestaurant)
        {
            if (idtable != tablerestaurant.IdTable)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tablerestaurant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TableRestaurantExists(tablerestaurant.IdTable))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tablerestaurant);
        }

        // GET: TABLERESTAURANTS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tablerestaurant = await _context.TablesRestaurant
                .FirstOrDefaultAsync(m => m.IdTable == id);
            if (tablerestaurant == null)
            {
                return NotFound();
            }

            return View(tablerestaurant);
        }

        // POST: TABLERESTAURANTS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var tablerestaurant = await _context.TablesRestaurant.FindAsync(id);
            if (tablerestaurant != null)
            {
                _context.TablesRestaurant.Remove(tablerestaurant);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TableRestaurantExists(int? id)
        {
            return _context.TablesRestaurant.Any(e => e.IdTable == id);
        }
    }
