public interface IExcelService
{
    Task<byte[]> GetExcel(List<PokemonModel> pokemons);
}