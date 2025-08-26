using System.Text.Json;

namespace ScreenSoundApi.Models;

public class FavoriteMusic
{
    public string Nome { get; set; }
    public List<Music> MusicasFavoritas { get; set; }

    public FavoriteMusic(string nome)
    {
        Nome = nome;
        MusicasFavoritas = new List<Music>();
    }

    public void AdicionarMusica(Music musica)
    {
        MusicasFavoritas.Add(musica);
    }

    public void ExibirMusicasFavoritas()
    {
        Console.WriteLine($"Musicas favoritas -> {Nome}");
        foreach (var musica in MusicasFavoritas)
        {
            Console.WriteLine($"- {musica.Nome} de {musica.Artista}, Tonalidade: {musica.Key}");
        }

        Console.WriteLine();
    }

    public void GerarArquivoJson()
    {
        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = MusicasFavoritas
        });
        string nomeDoArquivo = $"musicas-Favoritas-{Nome}.json";

        File.WriteAllText(nomeDoArquivo, json);
        Console.WriteLine($"Arquivo json criado com sucesso {Path.GetFullPath(nomeDoArquivo)}");

        var numero = 0;
    }

}