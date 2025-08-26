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
                
                //musicas[4].ExibirDetalhesDaMusica();
                
                //Generos musicais
                //LinqFilter.FiltrarTodosOsGenerosMusicais(musicas);
                
                //Artistas ordenados
                //LinqFilter.ExibirListaDeArtistasOrdenados(musicas, Order.Descending);
                
                //Artista por genero musical
                //LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "rock");
                
                //Musicas filtradas pelo artista
                //LinqFilter.FiltrarMusicasDeUmArtistas(musicas, "Coldplay");
                
                //Musicas filtradas pela tonalidade
                LinqFilter.FiltrarMusicasPelaTonalidade(musicas, "C#");
                
                var musicasFavoritasDaAlice = new FavoriteMusic("Alice");
                musicasFavoritasDaAlice.AdicionarMusica(musicas[1467]);
                musicasFavoritasDaAlice.AdicionarMusica(musicas[15]);
                musicasFavoritasDaAlice.AdicionarMusica(musicas[20]);
                musicasFavoritasDaAlice.AdicionarMusica(musicas[25]);
                musicasFavoritasDaAlice.AdicionarMusica(musicas[30]);
                
                musicasFavoritasDaAlice.ExibirMusicasFavoritas();
                
                musicasFavoritasDaAlice.GerarArquivoJson();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Temos um problema: {e.Message}");
            }
            
        } //libera o recurso httpClient
    }
}