namespace PokemonScisaDaniel.Models
{
    public class IndexViewModel
    {
        public IEnumerable<PokemonModel> Pokemons { get; set; } = new List<PokemonModel>();
        public IEnumerable<PokemonModel> Types { get; set; } = null!;
    }
}
