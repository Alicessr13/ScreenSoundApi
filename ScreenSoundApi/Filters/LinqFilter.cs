using System.Collections;
using ScreenSoundApi.Models;

namespace ScreenSoundApi.Filters;

public class LinqFilter
{
    public static void FiltrarTodosOsGenerosMusicais(List<Music> musics)
    {
        var todosOsGenerosMusicais = musics.Select(musicas => musicas.Genero).Distinct().ToList();

        foreach (var genero in todosOsGenerosMusicais)
        {
            Console.WriteLine(genero);
        }
    }

    public static void ExibirListaDeArtistasOrdenados(List<Music> musicas, Order orderBy)
    {
        var artistasOrdenados = orderBy == Order.Ascending ? 
            musicas.OrderBy(musica => musica.Artista).Select(music => music.Artista).Distinct().ToList() :  
            musicas.OrderByDescending(musica => musica.Artista).Select(music => music.Artista).Distinct().ToList();

        foreach (var artista in artistasOrdenados)
        {
            Console.WriteLine(artista);
        }
    }

    public static void FiltrarArtistasPorGeneroMusical(List<Music> musicas, string genero)
    {
        var artistasPorGeneroMusical = musicas.Where(musica => musica.Genero.Contains(genero)).Select(musicas => musicas.Artista ).Distinct().ToList();

        foreach (var artista in artistasPorGeneroMusical)
        {
            Console.WriteLine(artista);
        }
    }

    public static void FiltrarMusicasDeUmArtistas(List<Music> musicas, string artista)
    {
        var musicasDoArtista = musicas.Where(musica => musica.Artista.Equals(artista)).ToList();

        Console.WriteLine("Musicas do artista: "+artista);
        foreach (var musica in musicasDoArtista)
        {
            Console.WriteLine(musica.Nome);
        }
    }

    public static void FiltrarMusicasPelaTonalidade(List<Music> musicas,  string tonalidade)
    {
        var musicasRetornadas = musicas.Where(musica => musica.Key.Equals(tonalidade)).ToList();
        Console.WriteLine($"Musicas retornadas para tonalidade {tonalidade}:");
        foreach (var musica in musicasRetornadas)
        {
            Console.WriteLine($"- {musica.Nome}");
        }
    }
}