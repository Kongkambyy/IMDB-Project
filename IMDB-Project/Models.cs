namespace IMDB_Project;

public class TitleSearchResult
{
    public string Tconst { get; set; }
    public string PrimaryTitle { get; set; }
    public string TitleType { get; set; }
    public int? StartYear { get; set; }
    public decimal? AverageRating { get; set; }
    public int? NumVotes { get; set; }
}

public class TitleDetails
{
    public string Tconst { get; set; }
    public string PrimaryTitle { get; set; }
    public string OriginalTitle { get; set; }
    public string TitleType { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
    public int? RuntimeMinutes { get; set; }
    public bool IsAdult { get; set; }
    public decimal? AverageRating { get; set; }
    public int? NumVotes { get; set; }
    public string Genres { get; set; }
    public string Directors { get; set; }
    public string Writers { get; set; }
}

public class CastMember
{
    public string Nconst { get; set; }
    public string PrimaryName { get; set; }
    public string Category { get; set; }
    public string Job { get; set; }
    public string Characters { get; set; }
    public int Ordering { get; set; }
}

public class PersonSearchResult
{
    public string Nconst { get; set; }
    public string PrimaryName { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string Professions { get; set; }
}

public class PersonDetails
{
    public string Nconst { get; set; }
    public string PrimaryName { get; set; }
    public int? BirthYear { get; set; }
    public int? DeathYear { get; set; }
    public string Professions { get; set; }
    public string Tconst { get; set; }
    public string PrimaryTitle { get; set; }
    public int? StartYear { get; set; }
    public string RoleInTitle { get; set; }
}

public class AddTitleRequest
{
    public string PrimaryTitle { get; set; }
    public string TitleType { get; set; }
    public int? StartYear { get; set; }
    public int? RuntimeMinutes { get; set; }
    public string Genres { get; set; }
}

public class AddPersonRequest
{
    public string PrimaryName { get; set; }
    public int? BirthYear { get; set; }
    public string Professions { get; set; }
}

public class UpdateTitleRequest
{
    public string PrimaryTitle { get; set; }
    public string TitleType { get; set; }
    public int? StartYear { get; set; }
    public int? RuntimeMinutes { get; set; }
}