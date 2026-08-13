namespace FortniteCharacterTests;

using FortniteCharacterApi;
public class UnitTest1
{
    [Fact]
    public void GetAll_ReturnsAllCharacters()
    {
        var repository = new CharacterRepository();
        var result = repository.GetAll();
        Assert.NotEmpty(result);
    }

    [Fact]
    public void GetById_ReturnsCorrectCharacter_WhenIdExists()
    {
        var repository = new CharacterRepository();
        var result = repository.GetById(1);
        Assert.NotNull(result);
        Assert.Equal("Peely", result!.Name);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenIdDoesNotExist()
    {
        var repository = new CharacterRepository();
        var result = repository.GetById(999);
        Assert.Null(result);
    }

    [Fact]
    public void Add_AssignsNewIdAndAddsCharacter()
    {
        var repository = new CharacterRepository();
        var newCharacter = new Character { Name = "Skull Trooper", Rarity = "Epic", Favorite = false, Owned = true };
        var result = repository.Add(newCharacter);
        Assert.True(result.Id > 0);
        Assert.Contains(repository.GetAll(), c => c.Name == "Skull Trooper");
    }
    
    [Fact]
    public void Update_ChangesExistingCharacter_WhenIdExists()
    {
        var repository = new CharacterRepository();
        var updated = new Character { Name = "Peely", Rarity = "Epic", Favorite = false, Owned = true };
        var success = repository.Update(1, updated);
        var character = repository.GetById(1);
        Assert.True(success);
        Assert.False(character!.Favorite);
    }

    [Fact]
    public void Update_ReturnsFalse_WhenIdDoesNotExists()
    {
        var repository = new CharacterRepository();
        var updated = new Character { Name = "Nobody", Rarity = "Common", Favorite = false, Owned = false };
        var success = repository.Update(999, updated);
        Assert.False(success);
    }

    [Fact]
    public void Delete_RemoveCharacter_WhenIdExists()
    {
        var repository = new CharacterRepository();
        var success = repository.Delete(1);
        var character = repository.GetById(1);
        Assert.True(success);
        Assert.Null(character);
    }

    [Fact]
    public void Delete_ReturnsFalse_WhenIdDoesNotExist()
    {
        var repository = new CharacterRepository();
        var success = repository.Delete(999);
        Assert.False(success);
    }
}
