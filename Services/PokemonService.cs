using System.Text.Json;
using System.Threading.Tasks;
using PokemonScisaDaniel.Models;

public class PokemonService : IPokemonService
{
    HttpClient _httpClient;
    public PokemonService(IHttpClientFactory client)
    {
        _httpClient = client.CreateClient();
        _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    }
    public async Task<Result<IEnumerable<PokemonModel>>> GetAllPokemons()
    {
        try
        {
            //Primero obtengo la cantidad actual total de pokemon
            //sacar la cantidad de pokemon 
            var response = await _httpClient.GetAsync("pokemon?limit=1");
            if (!response.IsSuccessStatusCode)
                return Result<IEnumerable<PokemonModel>>.Fail("An error occurred while fetching pokemons.");

            var content = await response.Content.ReadAsStringAsync();
            int cantidad = System.Text.Json.JsonDocument.Parse(content).RootElement.GetProperty("count").GetInt32();




            // ya con la cantidad de pokemon , Obtengo todos los pokemon desde la api
            response = await _httpClient.GetAsync($"pokemon?limit={cantidad}");
            if (!response.IsSuccessStatusCode)
                return Result<IEnumerable<PokemonModel>>.Fail("An error occurred while fetching pokemons.");

            content = await response.Content.ReadAsStringAsync();
            var results = System.Text.Json.JsonDocument.Parse(content).RootElement.GetProperty("results");
            //Construyo la lista de pokemon
            var pokemon = JsonSerializer.Deserialize<IEnumerable<PokemonModel>>(results.GetRawText());
           
            pokemon = pokemon!.Select(x=>new PokemonModel
            {
                name = x.name.ToUpper(),
                url = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{(x.url.Trim().Split("/"))[6]}.png"
            });
            return Result<IEnumerable<PokemonModel>>.Ok(pokemon!);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<PokemonModel>>.Fail(ex.Message);
        }




    }
    public async Task<Result<PokemonDetailsModel>> GetPokemon(string name)
    {
        //Llamo a la api para obtener el pokemon 
        //en este caso lo hare solo con el nombre concatenado a la url 
        try
        {
            //en el pdf de la asignacion venia el endpoint "pokemon-species" , pero me parecio mas 
            //conveniente usar el endpoint "pokemon", ya que el otro tiene no abarca todos los pokemon, 
            //y la infomacion de este endpoint me parece mas connveniente para el proposito de la asignnacion
            var response = await _httpClient.GetAsync($"pokemon/{name}");

            if (!response.IsSuccessStatusCode)
                return Result<PokemonDetailsModel>.Fail("An error occurred while fetching the pokemon.");


            //obtengo el type, weight ,url de imagen si hay disponible
            var content = await response.Content.ReadAsStringAsync();
            var pokemon = JsonSerializer.Deserialize<PokemonDetailsModel>(content);
            var sprites = JsonDocument.Parse(content).RootElement.GetProperty("sprites")
                .GetProperty("other").GetProperty("official-artwork").GetProperty("front_default").GetString();

            var result = Result<PokemonDetailsModel>.Ok(pokemon!);
            result.Data!.imageUrl = sprites ?? "";
            return result;
        }
        catch (Exception ex)
        {
            return Result<PokemonDetailsModel>.Fail(ex.Message);
        }

    }
    public async Task<Result<List<PokemonModel>>> GetPokemonsByType(string name)
    {
        try
        {
            //obtengo los pokemon por tipo
            var response = await _httpClient.GetAsync($"type/{name}");

            if (!response.IsSuccessStatusCode)
                return Result<List<PokemonModel>>.Fail("An error occurred while fetching the pokemon.");


            var content = await response.Content.ReadAsStringAsync();
            //extraigo los pokemons del response
            var pokemonsJson = JsonDocument.Parse(content).RootElement.GetProperty("pokemon");
            var info = JsonSerializer.Deserialize<IEnumerable<PokemonTypeModel>>(pokemonsJson.GetRawText());
            
            var pokemonsList = info!.Select(x => new PokemonModel                       
            {
                name = x.pokemon.name.ToUpper(),
              
                url = $"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{(x.pokemon.url.Trim().Split("/"))[6]}.png"

            }).ToList();
            return Result<List<PokemonModel>>.Ok(pokemonsList);


        }
        catch (Exception ex)
        {
            return Result<List<PokemonModel>>.Fail(ex.Message);
        }
    }
    public async Task<Result<IEnumerable<PokemonModel>>> GetTypes()
    {
        //obtengo los tipos de pokemon    
        try
        {
           
            var response = await _httpClient.GetAsync($"type");

            if (!response.IsSuccessStatusCode)
                return Result<IEnumerable<PokemonModel>>.Fail("An error occurred while fetching the pokemon.");


            var content = await response.Content.ReadAsStringAsync();
            var results = JsonDocument.Parse(content).RootElement.GetProperty("results");

            var types = JsonSerializer.Deserialize<IEnumerable<PokemonModel>>(results.GetRawText());
            return Result<IEnumerable<PokemonModel>>.Ok(types!);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<PokemonModel>>.Fail(ex.Message);
        }

    }
    

}