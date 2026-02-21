using EShopApi.Context;
using EShopApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace EShopApi.Repositories;

public class CategoryRepository : BaseRepository<Category>
{
    public CategoryRepository(EShopApiDbContext context) : base(context)
    {
    }

    public List<Category> GetAllCategoriesWithProduct()
    {
        // Əgər hələ də qırmızıdırsa, Category entity-nin içinə bax (yuxarıda yazdığım kimi)
        return _context.Categories
                       .Include(c => c.Products)
                       .ToList();
    }
}