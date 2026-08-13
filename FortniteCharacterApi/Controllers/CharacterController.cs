
using Microsoft.AspNetCore.Mvc;

namespace FortniteCharacterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CharactersController : ControllerBase
{
    private readonly CharacterRepository _repository;
    public CharactersController(CharacterRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<List<Character>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Character> GetById(int id)
    {
        var character = _repository.GetById(id);
        if (character == null)
        {
            return NotFound();
        }
        return Ok(character);
    }
    [HttpPost]
    public ActionResult<Character> Create(Character character)
    {
        var created = _repository.Add(character);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id, Character character)
    {
        var success = _repository.Update(id, character);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var success = _repository.Delete(id);
        if (!success)
        {
            return NotFound();
        }
        return NoContent();
    }
}