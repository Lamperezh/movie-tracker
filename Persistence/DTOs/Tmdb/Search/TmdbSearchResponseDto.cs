using System.Text.Json.Serialization;

namespace Persistence.DTOs.Tmdb.Search;

public class TmdbSearchResponseDto
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("total_results")]
    public int TotalResults { get; set; }

    [JsonPropertyName("movies")]
    public List<TmdbSearchResultDto> Movies { get; set; } = new();

    [JsonPropertyName("tv_shows")]
    public List<TmdbSearchResultDto> TvShows { get; set; } = new();

    [JsonPropertyName("people")]
    public List<TmdbSearchResultDto> People { get; set; } = new();
}