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
                Console.WriteLine(resposta);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Temos um problema: {e.Message}");
            }
            
        } //libera o recurso httpClient
    }
}