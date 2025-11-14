using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PokemonScisaDaniel.Models;

namespace PokemonScisaDaniel.Controllers;

public class PokemonController : Controller
{
    IPokemonService _pokemonService;
    IExcelService _excelService;

    public PokemonController(IPokemonService _pokemonService,
        IExcelService _excelService)
    {
        this._pokemonService = _pokemonService;
        this._excelService = _excelService;
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetPokemons()
    {
        var pokemons = await _pokemonService.GetAllPokemons();
        var types = await _pokemonService.GetTypes();

        if (pokemons.Success && types.Success)
        {
            var viewModel = new IndexViewModel
            {
                Pokemons = pokemons.Data!,
                Types = types.Data!
            };
            return View(viewModel);
        }
        return View();
    }
    [HttpGet("Get/{name}")]
    public async Task<IActionResult> GetPokemon(string name)
    {
        var pokemon = await _pokemonService.GetPokemon(name);
        if (pokemon.Success)
        {
            return Ok(pokemon.Data);
        }
        return BadRequest();
    }
    [HttpPost("Email")]
    public IActionResult SendEmail([FromBody] EmailModel email)
    {

        //Essta seccion no funciona ya que me enfrente a unos problemas con el correo de microsoft
        try
        {
            var fromAddress = new MailAddress("test23ffj34@outlook.com", "d");
            var toAddress = new MailAddress(email.email, "d");
            string fromPassword = "calamarino12";  
            string subject = "Pokemon";
            string body = "Este es un mensaje de prueba";

            var smtp = new SmtpClient
            {
                Host = "smtp.office365.com",   
                Port = 587,                
                EnableSsl = true,           
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpGet("DownloadExcel")]
    public async Task<IActionResult> DownloadFullExcel()
    {
        var pokemons = await _pokemonService.GetAllPokemons();
        if (!pokemons.Success)
            return BadRequest();


        var stream = await _excelService.GetExcel(pokemons.Data!.ToList());
        return File(
                    stream,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Pokemon.xlsx"
                );

    }
    [HttpGet("GetByType/{id}")]
    public async Task<IActionResult> GetPokemonsByType(string id)
    {
        var pokemons = await _pokemonService.GetPokemonsByType(id);
        if (pokemons.Success)
        {
            return Ok(pokemons.Data);
        }
        return BadRequest();
    }
}