using System.Text.Json.Serialization;

namespace ScreenSoundApi.Models;

public class Music
{
    private string[] tonalidades = {"C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"};
    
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

    [JsonPropertyName("key")]
    public int KeyNumber { get; set; }  // Valor original do JSON

    [JsonIgnore] // não vai para o JSON
    public string Key => ToNoteString(KeyNumber);

    public string Tonalidade
    {
        get
        {
            return tonalidades[KeyNumber];
        }
    }

    public void ExibirDetalhesDaMusica()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duracao em segundos: {Duracao}");
        Console.WriteLine($"Ano: {Ano}");
        Console.WriteLine($"Genero musical: {Genero}");
        Console.WriteLine($"Tonalidade: {Key}");
        Console.WriteLine();
    }
    
    public static string ToNoteString(int number)
    {
        return number switch
        {
            0  => "C",
            1  => "C#",
            2  => "D",
            3  => "D#",
            4  => "E",
            5  => "F",
            6  => "F#",
            7  => "G",
            8  => "G#",
            9  => "A",
            10 => "A#",
            11 => "B",
            _  => number.ToString()
        };
    }
}