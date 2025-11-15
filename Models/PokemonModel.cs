public class PokemonModel
{
    public string name { get; set; } = null!;


    //UrlPage lo deje pensando que podria llegar a cambiar la url en algun momento
    //Pero como esta actualmente la api , podria usar unicamente el name en este modelo;
    public string url { get; set; } = string.Empty;

}
public class PokemonTypeModel
{
    public PokemonModel pokemon{ get; set; } = null!;
}

