using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetWebGestionCommandes.Data;
using ProjetWebGestionCommandes.Models;

namespace ProjetWebGestionCommandes.Controllers
{
    public class OrdersController : Controller
    {
        private readonly NorthwindContext _context;

        public OrdersController(NorthwindContext context)
        {
            _context = context;
        }

        // Index(Liste des commandes)
//Fonction: Affiche la liste des commandes avec possibilité de recherche

//Paramètre: recher(chaîne de recherche)

 //Fonctionnement:

//Filtre les commandes par ID client, ID commande ou affiche tout si aucun critère

//Retourne la vue avec les résultats

        // GET: Orders
        public async Task<IActionResult> Index(string recher)
        {
            var resutlat = await _context.Orders.Where(x => x.CustomerId == recher || x.OrderId.ToString() == recher || recher == null).ToListAsync();
            return View(resutlat);
            //var ordersContext = _context.Orders.Include(o => o.Customer).Include(o => o.Employee).Include(o => o.ShipViaNavigation);
            //return View(await ordersContext.ToListAsync());
        }

        // GET: Orders/Details/5
        //Details (Détails d'une commande)
        //Fonction: Affiche les détails d'une commande spécifique

        //Paramètre: id (ID de la commande)

        //Fonctionnement:

        //Vérifie si l'ID existe

        //Charge la commande avec les relations (Client, Employé, Transporteur)

        //Ajoute la liste des produits de la commande à ViewData

        //Retourne la vue avec les données
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["productList"] = _context.OrderDetails.Where(od => od.OrderId == id).ToList();

            return View(order);
        }

        // GET: Orders/Create
        //Create (Création de commande)
        //GET: Affiche le formulaire de création avec les listes déroulantes

        //POST: Traite la soumission du formulaire

        //Si valide: sauvegarde et redirige vers l'ajout de produits

        //Sinon: réaffiche le formulaire avec erreurs
        public IActionResult Create()
        {
            OrderManager.order = new Order();
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                OrderManager.order = order;
                return RedirectToAction("AjoutProd");
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Edit/5
        //Edit (Modification de commande)
        //GET: Affiche le formulaire pré-rempli

        //POST: Traite la mise à jour

        //Gère les erreurs de concurrence

        //Si valide: sauvegarde et redirige vers l'index

        //Sinon: réaffiche le formulaire
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            ViewData["productList"] = _context.OrderDetails.Where(od => od.OrderId == id).ToList();
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "ShipperId", order.ShipVia);
            return View(order);
        }

        // GET: Orders/Delete/5
        //Delete (Suppression de commande)
        //GET: Demande confirmation

        //POST: Effectue la suppression définitive
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Orders == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Orders == null)
            {
                return Problem("Entity set 'NorthwindContext.Orders'  is null.");
            }
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
          return (_context.Orders?.Any(e => e.OrderId == id)).GetValueOrDefault();
        }


        public IActionResult AjoutProd()
        {
            if(OrderManager.order == null)
                return NotFound();

            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductName");
            return View();
        }

        //AjoutProd: Permet d'ajouter des produits à une commande nouvellement créée

        //EditProd: Permet de modifier les détails d'un produit dans une commande

        //Terminer: Finalise la création d'une commande après ajout des produits

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjoutProd([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            if (orderDetail != null)
            {
                orderDetail.OrderId = OrderManager.order.OrderId;
                _context.Add(orderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction("AjoutProd");
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "ProductId", "ProductName", orderDetail.ProductId);
            return View(orderDetail);
        }
        public IActionResult Terminer()
        {
            var result = _context.OrderDetails.FirstOrDefault(od => od.OrderId == OrderManager.order.OrderId);
            if(result == null)
            {
                return RedirectToAction("AjoutProd");
            }
            return RedirectToAction("Index");
        }

        public IActionResult EditProd(int OrderId, int ProductId)
        {
            var product = _context.OrderDetails.FirstOrDefault(od => od.OrderId == OrderId && od.ProductId == ProductId);

            ViewData["product"] = product;
            ViewData["productName"] = _context.Products.FirstOrDefault(p => p.ProductId == product.ProductId).ProductName;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditProd(int ? id, [Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            if (orderDetail != null)
            {
                _context.OrderDetails.Update(orderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction("Edit", "Orders", new { id = orderDetail.OrderId });
            }
            return View(orderDetail);

        }

    }
}
