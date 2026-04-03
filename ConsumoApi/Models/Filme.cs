using System.Text.Json.Serialization;

namespace ConsumoApi.Models;

public class Filme
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Titulo { get; set; }

    [JsonPropertyName("overview")]
    public string Sinopse { get; set; }
    
    [JsonPropertyName("release_date")]
    public string DataLancamento { get; set; }
    
    [JsonPropertyName("poster_path")]
    public string Poster { get; set; }
    
    [JsonPropertyName("vote_average")]
    public double Avaliacao { get; set; }
    
    public string PosterUrlComplete => $"https://image.tmdb.org/t/p/w500{Poster}";
}

public class MovieResponse
                        {
    [JsonPropertyName("results")]
    public List<Filme> Results { get; set; }
}