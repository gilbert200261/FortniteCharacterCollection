
namespace FortniteCharacterApi;
public class CharacterRepository
{
   private readonly List<Character> _characters = new()
   {
       new Character { Id = 1, Name = "Peely", Rarity = "Epic", Favorite = true, Owned = true },
       new Character { Id = 2, Name = "Jonesy", Rarity = "Common", Favorite = false, Owned = true },
       new Character { Id = 3, Name = "Fishstick", Rarity = "Legendary", Favorite = true, Owned = true },
       new Character { Id = 4, Name = "Spiderman", Rarity = "Marvel", Favorite = true, Owned = false },
   };  
   public List<Character> GetAll() => _characters;
   public Character? GetById(int id) => _characters.FirstOrDefault(c => c.Id == id);
   public Character Add(Character character)
    {
        character.Id = _characters.Count == 0? 1 : _characters.Max(c => c.Id) + 1;
        _characters.Add(character);
        return character;
    }

    public bool Update(int id, Character updated)
    {
        var existing = GetById(id);
        if (existing == null)
        {
            return false;
        }
        existing.Name = updated.Name;
        existing.Rarity = updated.Rarity;
        existing.Favorite = updated.Favorite;
        existing.Owned = updated.Owned;
        return true;
    }
    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing == null)
        {
            return false;
        }
        _characters.Remove(existing);
        return true;
    }
}
