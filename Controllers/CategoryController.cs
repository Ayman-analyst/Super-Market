using Microsoft.AspNetCore.Mvc;
using Super_Market.Models;
using System.Collections.Generic;
using System.Linq;

namespace Super_Market.Controllers

{
    public class CategoryController : Controller
    {
        private readonly IRepository<Category> _repo;

        public CategoryController(IRepository<Category> repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _repo.GetAll();
            return View(categories);
        }
    }
}