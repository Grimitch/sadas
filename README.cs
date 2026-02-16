using System.Collections.Generic;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }

    public virtual ICollection<Order> Orders { get; set; }
    public virtual ICollection<Review> Reviews { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    public virtual Category Category { get; set; }

    public virtual ICollection<Review> Reviews { get; set; }
}

public class Category
{
    public int Id { get; set; }
    public string Title { get; set; }

    public virtual ICollection<Product> Products { get; set; }
}

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; }

    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public string Comment { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; }

    public int ProductId { get; set; }
    public virtual Product Product { get; set; }
}

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

  using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Review> Reviews { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

var product = _context.Products.First();
var categoryName = product.Category.Title;

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

  using System.Collections.Generic;
using System.Linq;

public class Repository<T> where T : class
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public List<T> GetAll()
    {
        return _context.Set<T>().ToList();
    }

    public T GetById(int id)
    {
        return _context.Set<T>().Find(id);
    }

    public void Add(T entity)
    {
        _context.Set<T>().Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var entity = _context.Set<T>().Find(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
    }
}

---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
public class ProductService
{
    private readonly Repository<Product> _repository;

    public ProductService(Repository<Product> repository)
    {
        _repository = repository;
    }

    public void CreateProduct()
    {
        var product = new Product
        {
            Name = "Phone",
            Price = 500
        };

        _repository.Add(product);
    }

    public void ShowProducts()
    {
        var products = _repository.GetAll();

        foreach (var p in products)
        {
            Console.WriteLine(p.Name);

            // Lazy Loading тут спрацює
            if (p.Category != null)
            {
                Console.WriteLine("Category: " + p.Category.Title);
            }
        }
    }
}
