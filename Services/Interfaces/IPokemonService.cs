using PokemonScisaDaniel.Models;

public interface IPokemonService
{
    Task<Result<IEnumerable<PokemonModel>>> GetAllPokemons();
    Task<Result<PokemonDetailsModel>> GetPokemon(string name);
    Task<Result<List<PokemonModel>>> GetPokemonsByType(string name);
    Task<Result<IEnumerable<PokemonModel>>> GetTypes();
    
}