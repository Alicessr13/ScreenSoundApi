using System.Text.Json.Serialization;

namespace ScreenSoundApi.Models;

public class Music
{
    [JsonPropertyName("song")]
    public string? Nome { get; set; }
    
    [JsonPropertyName("artist")]
    public string? Artista { get; set; }
    
    [JsonPropertyName("duration_ms")]
    public int? Duracao { get; set; }
    
    [JsonPropertyName("year")]
    public string? Ano { get; set; }
    
    [JsonPropertyName("genre")]
    public string? Genero { get; set; }

    public void ExibirDetalhesDaMusica()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duracao em segundos: {Duracao}");
        Console.WriteLine($"Ano: {Ano}");
        Console.WriteLine($"Genero musical: {Genero}");
        Console.WriteLine();
    }
}