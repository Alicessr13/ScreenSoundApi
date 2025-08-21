using System.Text.Json;
using ScreenSoundApi.Filters;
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
                /*foreach (var musica in musicas)
                {
                    musica.ExibirDetalhesDaMusica();
                }*/
                
                //Generos musicais
                LinqFilter.FiltrarTodosOsGenerosMusicais(musicas);
                
                //Artistas ordenados
                LinqFilter.ExibirListaDeArtistasOrdenados(musicas, Order.Descending);
                
                //Artista por genero musical
                LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "rock");
                
                //Musicas filtradas pelo artista
                LinqFilter.FiltrarMusicasDeUmArtistas(musicas, "Coldplay");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Temos um problema: {e.Message}");
            }
            
        } //libera o recurso httpClient
    }
}