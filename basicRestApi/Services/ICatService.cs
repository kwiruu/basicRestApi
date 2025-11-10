using basicRestApi.Models;

namespace basicRestApi.Services;

public interface ICatService
{
    IEnumerable<Cat> GetAllCats();
    Cat? GetCatById(int id);
    Cat CreateCat(Cat newCat);
    bool UpdateCat(int id, Cat updatedCat);
    bool DeleteCat(int id);
}