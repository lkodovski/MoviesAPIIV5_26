using MoviesAPIIV5.Data;
using MoviesAPIIV5.Models;
using MoviesAPIIV5.Repository.IRepository;

namespace MoviesAPIIV5.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public bool CreateCategory(Category category)
        {
            _db.Categories.Add(category);
            return Save();
        }

        public bool DeleteCategory(Category category)
        {
            _db.Categories.Remove(category);
            return Save();
        }

        public bool ExistCategory(int id)
        {
            return _db.Categories.Any(c => c.Id == id);
        }

        public bool ExistCategory(string name)
        {
            return _db.Categories.Any(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
        }

        public ICollection<Category> GetCategories()
        {
            return _db.Categories.OrderBy(c => c.Name).ToList();
        }

        public Category GetCategory(int categoryId)
        {
            return _db.Categories.FirstOrDefault(c => c.Id == categoryId);
        }

        public bool Save()
        {
            return _db.SaveChanges() >= 0 ? true : false;
        }

        public bool UpdateCategory(Category category)
        {
            category.CreatedDate = DateTime.Now;
            var existingCategory = _db.Categories.Find(category.Id);
            if(existingCategory != null)
            {
                _db.Entry(existingCategory).CurrentValues.SetValues(category);
              
            }
            else
            {
                _db.Categories.Update(category);
            }
            
            return Save();
        }
    }
}
