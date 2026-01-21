using CQRS_Demo.Data;
using CQRS_Demo.Models;

namespace CQRS_Demo.CQRS.Query
{
    public class GetAllProductQueryHandler
    {
        readonly AppDbContex _context;
        public GetAllProductQueryHandler(AppDbContex contex)
        {
           _context = contex;
        }
        public  async Task<List<Product>> Handle(GetAllProductQuery query)
        {
            return await Task.FromResult(_context.Products.ToList());
        }
    }
}
