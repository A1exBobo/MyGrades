
namespace MyGrades.HelperClasses;

public static class DatabaseConfig
{
    public static string DatabasePath =>
        Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "MyDatabase.sqlite");

    public static string ConnectionString =>
        $"Data Source={DatabasePath};Version=3;Foreign Keys=True;";
}
