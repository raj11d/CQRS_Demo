using CQRS_Demo.CQRS.Command;
using CQRS_Demo.CQRS.Query;
using Microsoft.AspNetCore.Mvc;

namespace CQRS_Demo.Controllers
{
    public class ProductController : Controller
    {
        private readonly CreateProductHandler _createProductHandler;
        private readonly GetAllProductQueryHandler _getAllProductQueryHandler;

        public ProductController(CreateProductHandler createProductHandler, GetAllProductQueryHandler getAllProductQueryHandler)
        {
            _createProductHandler = createProductHandler;
            _getAllProductQueryHandler = getAllProductQueryHandler;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _getAllProductQueryHandler.Handle(new GetAllProductQuery());
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand command)
        {
            if (ModelState.IsValid)
            {
                await _createProductHandler.Handle(command);
                return RedirectToAction("Index");
            }
            return View(command);
        }
    }
}
