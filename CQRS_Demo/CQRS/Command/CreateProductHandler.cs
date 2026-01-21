using CQRS_Demo.Data;
using CQRS_Demo.Models;

namespace CQRS_Demo.CQRS.Command
{
    public class CreateProductHandler
    {
        public readonly AppDbContex _context;
        public CreateProductHandler(AppDbContex context)
        {
            _context = context;
        }
        public async Task Handle(CreateProductCommand command)
        {
            Product product = new Product
            {
                Name = command.Name,
                Description = command.Description
            };
            _context.Products.Add(product);
            await  _context.SaveChangesAsync();
        }
    }
}
