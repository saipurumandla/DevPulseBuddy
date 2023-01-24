using System.Data;
using System.Globalization;
using Dapper;

namespace DevPulseBuddy.Data;

public class DateTimeTypeHandler : SqlMapper.TypeHandler<DateTime>
{
    public static readonly DateTimeTypeHandler Instance = new();

    public override void SetValue(IDbDataParameter parameter, DateTime value)
    {
        parameter.Value = value.ToString("O");
    }

    public override DateTime Parse(object value)
    {
        if (value is string s &&
            DateTime.TryParse(s, null, DateTimeStyles.RoundtripKind, out var dt))
            return dt;
        return DateTime.MinValue;
    }
}
