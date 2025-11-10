using Microsoft.AspNetCore.Mvc;
using basicRestApi.Models;
using basicRestApi.Services;

namespace basicRestApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatController : ControllerBase
{
    private readonly ICatService _catService;

    public CatController(ICatService catService)
    {
        _catService = catService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Cat>> GetAllCats()
    {
        return Ok(_catService.GetAllCats());
    }

    [HttpGet("{id}")]
    public ActionResult<Cat> GetCatById(int id)
    {
        var cat = _catService.GetCatById(id);
        if (cat == null) return NotFound();
        return Ok(cat);
    }

    [HttpPost]
    public ActionResult<Cat> CreateCat([FromBody] Cat newCat)
    {
        var createdCat = _catService.CreateCat(newCat);
        return CreatedAtAction(nameof(GetCatById), new { id = createdCat.Id }, createdCat);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateCat(int id, [FromBody] Cat updatedCat)
    {
        var result = _catService.UpdateCat(id, updatedCat);
        if (!result) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteCat(int id)
    {
        var result = _catService.DeleteCat(id);
        if (!result) return NotFound();
        return NoContent();
    }
}
