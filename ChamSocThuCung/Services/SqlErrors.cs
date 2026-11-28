using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ChamSocThuCung.Services;

internal static class SqlErrors
{
    public static bool IsConflict(Exception exception) =>
        exception is DbUpdateConcurrencyException || GetSqlNumber(exception) == 1205;

    public static bool IsDuplicate(DbUpdateException exception) => GetSqlNumber(exception) is 2601 or 2627;

    private static int? GetSqlNumber(Exception exception)
    {
        // EF Core can wrap a transient SQL error in more than one exception.
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sql)
                return sql.Number;
        }
        return null;
    }
}
