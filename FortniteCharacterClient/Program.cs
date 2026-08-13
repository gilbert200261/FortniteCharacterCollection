using System.Net.Http.Json;
using FortniteCharacterClient;

var httpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5198")
};

var running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("=== Fortnite Character Collection ===");
    Console.WriteLine("1. View all characters");
    Console.WriteLine("2. Add a character");
    Console.WriteLine("3. Edit a character");
    Console.WriteLine("4. Delete a character");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            await ViewAllCharacters(httpClient);
            break;
        case "2":
            await AddCharacter(httpClient);
            break;
        case "3":
            await EditCharacter(httpClient);
            break;
        case "4":
            await DeleteCharacter(httpClient);
            break;
        case "5":
            running = false;
            break;
        default:
            Console.WriteLine("Invalid option, try again.");
            break;

    }
}
async Task ViewAllCharacters(HttpClient client)
{
    var characters = await httpClient.GetFromJsonAsync<List<FortniteCharacterClient.Character>>("api/characters");
    if (characters == null || characters.Count == 0)
    {
        Console.WriteLine("No characters found.");
        return;
    }
    
    foreach (var character in characters)
    {
        Console.WriteLine($"{character.Id}: {character.Name} ({character.Rarity}) - Favorite: {character.Favorite}, Owned: {character.Owned}");
    }  
}

async Task AddCharacter(HttpClient client)
{
    Console.Write("Name: ");
    var name = Console.ReadLine() ?? string.Empty;
    
    Console.Write("Rarity: ");
    var rarity = Console.ReadLine() ?? string.Empty;

    Console.Write("Favorite (y/n): ");
    var favoriteInput = Console.ReadLine();
    var favorite = favoriteInput?.Trim().ToLower() == "y";

    Console.Write("Owned (y/n): ");
    var ownedInput = Console.ReadLine();
    var owned = ownedInput?.Trim().ToLower() == "y";

    var newCharacter = new Character
    {
        Name = name,
        Rarity = rarity,
        Favorite = favorite,
        Owned = owned
    };
    var response = await client.PostAsJsonAsync("api/characters", newCharacter);
    
    if (response.IsSuccessStatusCode)
    {
        var created = await response.Content.ReadFromJsonAsync<Character>();
        Console.WriteLine($"Added! New Character id: {created?.Id}");
    }
    else
    {
        Console.WriteLine("Failed to add character.");
    }
}

async Task DeleteCharacter(HttpClient client)
{
    Console.Write("Enter the id of the character to delete: ");
    var input = Console.ReadLine();

    if (!int.TryParse(input, out var id))
    {
        Console.WriteLine("That's not a valid number.");
        return;
    }
    var response = await client.DeleteAsync($"api/characters/{id}");

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Character deleted.");
    }
    else
    {
        Console.WriteLine("Character not found.");
    }
}

async Task EditCharacter(HttpClient client)
{
    Console.Write("Enter the id of the character to edit: ");
    var input = Console.ReadLine();

    if (!int.TryParse(input, out var id))
    {
        Console.WriteLine("That's not a valid number.");
        return;
    }

    Console.Write("New name: ");
    var name = Console.ReadLine() ?? string.Empty;

    Console.Write("New rarity: ");
    var rarity = Console.ReadLine() ?? string.Empty;

    Console.Write("Favorite (y/n): ");
    var favoriteInput = Console.ReadLine();
    var favorite = favoriteInput?.Trim().ToLower() == "y";

    Console.Write("Owned (y/n): ");
    var ownedInput = Console.ReadLine();
    var owned = ownedInput?.Trim().ToLower() == "y";

    var updatedCharacter = new Character
    {
        Name = name,
        Rarity = rarity,
        Favorite = favorite,
        Owned = owned
    };

    var response = await client.PutAsJsonAsync($"api/characters/{id}", updatedCharacter);

    if (response.IsSuccessStatusCode)
    {
        Console.WriteLine("Character updated.");
    }
    else
    {
        Console.WriteLine("Character not found.");
    }
}