using MVCDataFusion.Models;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
namespace MVCDataFusion.Services;
public class DataService
{
    public List<DataItem> LeerCSV(string ruta)
    {
        var lista = new List<DataItem>();

        if (!File.Exists(ruta)) return lista;

        var lineas = File.ReadAllLines(ruta);

        for (int i = 1; i < lineas.Length; i++)
        {
            var col = lineas[i].Split(',');

            if (col.Length < 6) continue;

            double edad = 0;
            double.TryParse(col[5], out edad);

            lista.Add(new DataItem
            {
                Id = i + 100,
                Nombre = col[3].Replace("\"", ""),
                Categoria = "Clase " + col[2],
                Valor = edad
            });
        }

        return lista;
    }

    public async Task<List<DataItem>> LeerAPI()
    {
        var lista = new List<DataItem>();

        using (HttpClient client = new HttpClient())
        {
            var json = await client.GetStringAsync("https://jsonplaceholder.typicode.com/users");

            var personas = JsonConvert.DeserializeObject<List<Persona>>(json);

            foreach (var p in personas)
            {
                lista.Add(new DataItem
                {
                    Id = p.id + 1000,
                    Nombre = p.name,
                    Categoria = p.username,
                    Valor = 1
                });
            }
        }

        return lista;
    }

    public List<DataItem> LeerJSON(string ruta)
    {
        var lista = new List<DataItem>();

        var json = System.IO.File.ReadAllText(ruta);
        dynamic datos = Newtonsoft.Json.JsonConvert.DeserializeObject(json);

        int i = 1;

        foreach (var item in datos)
        {
            lista.Add(new DataItem
            {
                Id = item.id != null ? (int)item.id : i++,
                Nombre = item.nombre != null ? (string)item.nombre : "Sin nombre",
                Categoria = item.categoria != null ? (string)item.categoria : "General",
                Valor = item.valor != null ? (double)item.valor : 0
            });
        }

        return lista;
    }
}