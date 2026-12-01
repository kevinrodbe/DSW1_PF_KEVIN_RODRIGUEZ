using Microsoft.Data.SqlClient;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Services;

public static class SqlErrors
{
    public const string StaleRecord = "El registro fue modificado por otro usuario. Vuelva a cargarlo e intente de nuevo";

    public static bool IsDuplicate(this SqlException exception) => exception.Number is 2601 or 2627;

    public static bool IsDeadlock(this SqlException exception) => exception.Number == 1205;
}
