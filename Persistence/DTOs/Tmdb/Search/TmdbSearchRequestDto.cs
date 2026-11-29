namespace Persistence.DTOs.Tmdb.Search;

public class TmdbSearchRequestDto
{
    public string Query { get; set; } = string.Empty;

    public bool IncludeAdult { get; set; } = false;

    public string Language { get; set; } = "uk-UA";

    public int Page { get; set; } = 1;
}