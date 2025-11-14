public class PokemonDetailsModel
{
    public string name { get; set; } = null!;
    public int height { get; set; }
    public int weight { get; set; }
    public List<TypePokemon> types { get; set; } = new();
    public string imageUrl { get; set; } = "";
}
public class TypePokemon
{
    public NameType type { get; set; } = null!;
}
public class NameType
{
    public string name { get; set; } = null!;
}