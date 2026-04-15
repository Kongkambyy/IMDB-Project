using Microsoft.Data.SqlClient;

namespace IMDB_Project;

public class ImdbService
{
    private readonly string _conn;

    public ImdbService(IConfiguration config)
    {
        _conn = config.GetConnectionString("IMDB");
    }
    
    public async Task<List<TitleSearchResult>> SearchTitles(string query)
    {
        var results = new List<TitleSearchResult>();
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_SearchTitles", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@query", query);
        await con.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new TitleSearchResult
            {
                Tconst        = reader["tconst"].ToString(),
                PrimaryTitle  = reader["primaryTitle"].ToString(),
                TitleType     = reader["titleType"].ToString(),
                StartYear     = reader["startYear"] as int?,
                AverageRating = reader["AverageRating"] as decimal?,
                NumVotes      = reader["NumVotes"] as int?
            });
        }
        return results;
    }

    public async Task<(TitleDetails details, List<CastMember> cast)> GetTitleDetails(string tconst)
    {
        TitleDetails details = null;
        var cast = new List<CastMember>();

        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_GetTitleDetails", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@tconst", tconst);
        await con.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            details = new TitleDetails
            {
                Tconst          = reader["tconst"].ToString(),
                PrimaryTitle    = reader["primaryTitle"].ToString(),
                OriginalTitle   = reader["originalTitle"]?.ToString(),
                TitleType       = reader["titleType"]?.ToString(),
                StartYear       = reader["startYear"] as int?,
                EndYear         = reader["endYear"] as int?,
                RuntimeMinutes  = reader["runtimeMinutes"] as int?,
                IsAdult         = (bool)reader["isAdult"],
                AverageRating   = reader["AverageRating"] as decimal?,
                NumVotes        = reader["NumVotes"] as int?,
                Genres          = reader["Genres"]?.ToString(),
                Directors       = reader["Directors"]?.ToString(),
                Writers         = reader["Writers"]?.ToString()
            };
        }

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
        {
            cast.Add(new CastMember
            {
                Nconst      = reader["nconst"].ToString(),
                PrimaryName = reader["primaryName"].ToString(),
                Category    = reader["Category"]?.ToString(),
                Job         = reader["Job"]?.ToString(),
                Characters  = reader["Characters"]?.ToString(),
                Ordering    = (short)reader["Ordering"]
            });
        }

        return (details, cast);
    }

    public async Task<List<PersonSearchResult>> SearchPersons(string query)
    {
        var results = new List<PersonSearchResult>();
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_SearchPersons", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@query", query);
        await con.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new PersonSearchResult
            {
                Nconst      = reader["nconst"].ToString(),
                PrimaryName = reader["primaryName"].ToString(),
                BirthYear   = reader["birthYear"] as int?,
                DeathYear   = reader["deathYear"] as int?,
                Professions = reader["Professions"]?.ToString()
            });
        }
        return results;
    }
    
    public async Task<List<PersonDetails>> GetPersonDetails(string nconst)
    {
        var results = new List<PersonDetails>();
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_GetPersonDetails", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@nconst", nconst);
        await con.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new PersonDetails
            {
                Nconst       = reader["nconst"].ToString(),
                PrimaryName  = reader["primaryName"].ToString(),
                BirthYear    = reader["birthYear"] as int?,
                DeathYear    = reader["deathYear"] as int?,
                Professions  = reader["Professions"]?.ToString(),
                Tconst       = reader["tconst"]?.ToString(),
                PrimaryTitle = reader["primaryTitle"]?.ToString(),
                StartYear    = reader["startYear"] as int?,
                RoleInTitle  = reader["RoleInTitle"]?.ToString()
            });
        }
        return results;
    }

    public async Task<string> AddTitle(AddTitleRequest req)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_AddTitle", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@primaryTitle",   req.PrimaryTitle);
        cmd.Parameters.AddWithValue("@titleType",      req.TitleType);
        cmd.Parameters.AddWithValue("@startYear",      (object)req.StartYear      ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@runtimeMinutes", (object)req.RuntimeMinutes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@genres",         (object)req.Genres         ?? DBNull.Value);

        var outParam = new SqlParameter("@newTconst", System.Data.SqlDbType.NVarChar, 12)
            { Direction = System.Data.ParameterDirection.Output };
        cmd.Parameters.Add(outParam);

        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
        return outParam.Value.ToString();
    }
    
    public async Task<string> AddPerson(AddPersonRequest req)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_AddPerson", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@primaryName",  req.PrimaryName);
        cmd.Parameters.AddWithValue("@birthYear",    (object)req.BirthYear    ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@professions",  (object)req.Professions  ?? DBNull.Value);

        var outParam = new SqlParameter("@newNconst", System.Data.SqlDbType.NVarChar, 12)
            { Direction = System.Data.ParameterDirection.Output };
        cmd.Parameters.Add(outParam);

        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
        return outParam.Value.ToString();
    }
    
    public async Task UpdateTitle(string tconst, UpdateTitleRequest req)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_UpdateTitle", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@tconst",          tconst);
        cmd.Parameters.AddWithValue("@primaryTitle",    (object)req.PrimaryTitle    ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@titleType",       (object)req.TitleType       ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@startYear",       (object)req.StartYear       ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@runtimeMinutes",  (object)req.RuntimeMinutes  ?? DBNull.Value);
        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
    
    public async Task DeleteTitle(string tconst)
    {
        using var con = new SqlConnection(_conn);
        using var cmd = new SqlCommand("sp_DeleteTitle", con) { CommandType = System.Data.CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@tconst", tconst);
        await con.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}