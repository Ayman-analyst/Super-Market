using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ProductController : Controller
{
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;

    public ProductController(IRepository<Product> productRepository,
                             IRepository<Category> categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<ViewResult> Index(int? categoryId)
    {
        var products = await _productRepository.GetAll();

        if (categoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
        }

        var categories = await _categoryRepository.GetAll();
        ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", categoryId);

        return View(products);
    }

    public async Task<IActionResult> FilterByCategory(int? categoryId)
    {
        var products = await _productRepository.GetAll();

        if (categoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
        }

        return PartialView("_ProductTable", products);
    }

}
