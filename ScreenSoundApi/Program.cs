using System.Text.Json;
using ScreenSoundApi.Models;

internal class Program
{
    public static async Task Main(string[] args)
    {
        using (HttpClient client = new HttpClient()) //using nesse contexto serve para gerenciar um recurso
        {
            try
            {
                string resposta =
                    await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
                //Console.WriteLine(resposta);
                
                var musicas = JsonSerializer.Deserialize<List<Music>>(resposta);
                //Console.WriteLine($"Quantidade de musicas: {musicas.Count}");
                foreach (var musica in musicas)
                {
                    musica.ExibirDetalhesDaMusica();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Temos um problema: {e.Message}");
            }
            
        } //libera o recurso httpClient
    }
}