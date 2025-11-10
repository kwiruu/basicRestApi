using basicRestApi.Data;
using basicRestApi.Models;
using Microsoft.EntityFrameworkCore;

namespace basicRestApi.Services;

public class CatService : ICatService
{
    private readonly CatDbContext _context;

    public CatService(CatDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Cat> GetAllCats()
    {
        return _context.CatTable.ToList();
    }

    public Cat? GetCatById(int id)
    {
        return _context.CatTable.FirstOrDefault(c => c.Id == id);
    }

    public Cat CreateCat(Cat newCat)
    {
        _context.CatTable.Add(newCat);
        _context.SaveChanges();
        return newCat;
    }

    public bool UpdateCat(int id, Cat updatedCat)
    {
        var existingCat = _context.CatTable.FirstOrDefault(c => c.Id == id);
        if (existingCat == null) return false;

        existingCat.Name = updatedCat.Name;
        existingCat.Age = updatedCat.Age;
        existingCat.LivesLeft = updatedCat.LivesLeft;
        existingCat.Breed = updatedCat.Breed;

        _context.SaveChanges();
        return true;
    }

    public bool DeleteCat(int id)
    {
        var cat = _context.CatTable.FirstOrDefault(c => c.Id == id);
        if (cat == null) return false;

        _context.CatTable.Remove(cat);
        _context.SaveChanges();
        return true;
    }
}
