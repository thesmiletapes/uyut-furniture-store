using UyutFurnitureStore.Bedin.WPF.Data;
using UyutFurnitureStore.Bedin.WPF.Models;

namespace UyutFurnitureStore.Bedin.WPF.Services;

public sealed class CategoryService
{
    public List<Category> GetAll()
    {
        const string sql = "SELECT id, name, description FROM categories ORDER BY id;";
        return Db.Query(sql, r => new Category
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Description = r.GetString(2)
        });
    }
}
