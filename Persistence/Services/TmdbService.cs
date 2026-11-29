using Persistence.DTOs.Tmdb.Actor;
using Persistence.DTOs.Tmdb.Movie;
using Persistence.DTOs.Tmdb.Search;
using Persistence.DTOs.Tmdb.TV;
using Persistence.DTOs.Tmdb.Videos;

namespace Persistence.Services;

public class TmdbService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public TmdbService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<TmdbMovieResponseDto?> DiscoverMoviesAsync(TmdbDiscoverMoviesRequestDto filters)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var queryParams = TmdbQueryBuilder.BuildMovieQuery(filters);
        var queryString = TmdbHelper.BuildQueryString(queryParams);

        var response = await client.GetAsync(
            $"discover/movie?{queryString}");

        return await TmdbHelper.ReadResponseAsync<TmdbMovieResponseDto>(
            response);
    }

    public async Task<TmdbMovieDetailsDto?> GetMovieDetailsAsync(int movieId)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"movie/{movieId}?language=uk-UA&append_to_response=credits");

        return await TmdbHelper.ReadResponseAsync<TmdbMovieDetailsDto>(
            response);
    }

    public async Task<TmdbMovieResponseDto?> GetPopularMoviesAsync(int page = 1)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"movie/popular?language=uk-UA&page={page}");

        return await TmdbHelper.ReadResponseAsync<TmdbMovieResponseDto>(
            response);
    }

    public async Task<TmdbPersonDto?> GetPersonDetailsAsync(int personId)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"person/{personId}?language=uk-UA&append_to_response=movie_credits,tv_credits");

        return await TmdbHelper.ReadResponseAsync<TmdbPersonDto>(
            response);
    }

    public async Task<TmdbTvResponseDto?> DiscoverTvAsync(TmdbDiscoverTvRequestDto filters)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var queryParams = TmdbQueryBuilder.BuildTvQuery(filters);
        var queryString = TmdbHelper.BuildQueryString(queryParams);

        var response = await client.GetAsync(
            $"discover/tv?{queryString}");

        return await TmdbHelper.ReadResponseAsync<TmdbTvResponseDto>(
            response);
    }

    public async Task<TmdbTvDetailsDto?> GetTvDetailsAsync(int tvId)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"tv/{tvId}?language=uk-UA&append_to_response=credits");

        return await TmdbHelper.ReadResponseAsync<TmdbTvDetailsDto>(
            response);
    }

    public async Task<TmdbTvResponseDto?> GetPopularTvAsync(int page = 1)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"tv/popular?language=uk-UA&page={page}");

        return await TmdbHelper.ReadResponseAsync<TmdbTvResponseDto>(
            response);
    }
    
    public async Task<TmdbVideosResponseDto?> GetMovieVideosAsync(int movieId)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"movie/{movieId}/videos?language=uk-UA");

        return await TmdbHelper.ReadResponseAsync<TmdbVideosResponseDto>(
            response);
    }
    
    public async Task<TmdbVideosResponseDto?> GetTvVideosAsync(int tvId)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var response = await client.GetAsync(
            $"tv/{tvId}/videos?language=uk-UA");

        return await TmdbHelper.ReadResponseAsync<TmdbVideosResponseDto>(
            response);
    }
    
    public async Task<TmdbSearchResponseDto?> SearchAsync(
        TmdbSearchRequestDto filters)
    {
        var client = _httpClientFactory.CreateClient("TMDB");

        var queryParams = TmdbQueryBuilder.BuildSearchQuery(filters);
        var queryString = TmdbHelper.BuildQueryString(queryParams);

        var response = await client.GetAsync(
            $"search/multi?{queryString}");

        var tmdbResult = await TmdbHelper.ReadResponseAsync<TmdbMultiSearchResponseDto>(
            response);

        if (tmdbResult == null) 
            return null;

        return new TmdbSearchResponseDto
        {
            Page = tmdbResult.Page,
            TotalPages = tmdbResult.TotalPages,
            TotalResults = tmdbResult.TotalResults,

            Movies = tmdbResult.Results
                .Where(x => x.MediaType == "movie")
                .ToList(),

            TvShows = tmdbResult.Results
                .Where(x => x.MediaType == "tv")
                .ToList(),

            People = tmdbResult.Results
                .Where(x => x.MediaType == "person")
                .ToList()
        };
    }
}