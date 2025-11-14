public class ExcelService : IExcelService
{
    public async Task<byte[]> GetExcel(List<PokemonModel> pokemons)
    {
        using (var workbook = new ClosedXML.Excel.XLWorkbook()){
            var hoja = workbook.Worksheets.Add("Datos");

            hoja.Cell(1, 1).Value = "Nombre";
            hoja.Cell(1, 2).Value = "Url";

            for (int i = 0; i < pokemons.Count; i++)
            {
                hoja.Cell(i + 2, 1).Value = pokemons[i].name;
                hoja.Cell(i + 2, 2).Value = pokemons[i].url;
            }
            // Ejemplo de datos
            

            // Guardar en un MemoryStream
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return content;
                // 
            }
        }
    }
}