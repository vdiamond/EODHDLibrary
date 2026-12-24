using EODHDLibrary.Enums;

namespace EODHDLibrary.Internal;

/// <summary>Validates caller arguments before any HTTP request is sent.</summary>
internal static class ArgumentGuard
{
    public static void RequireString(string? value, string paramName)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty or whitespace.", paramName);
        }
    }

    public static void RequireOptionalString(string? value, string paramName)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be empty or whitespace.", paramName);
        }
    }

    public static IReadOnlyList<string> RequireSymbols(IEnumerable<string>? symbols, string paramName)
    {
        if (symbols is null)
        {
            throw new ArgumentNullException(paramName);
        }

        var list = symbols as IReadOnlyList<string> ?? symbols.ToList();
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one symbol is required.", paramName);
        }

        for (var i = 0; i < list.Count; i++)
        {
            if (list[i] is null)
            {
                throw new ArgumentNullException(paramName, "Symbol entries cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(list[i]))
            {
                throw new ArgumentException("Symbol entries cannot be empty or whitespace.", paramName);
            }
        }

        return list;
    }

    public static void RequireOptionalSymbols(IEnumerable<string>? symbols, string paramName)
    {
        if (symbols is null)
        {
            return;
        }

        foreach (var symbol in symbols)
        {
            if (symbol is null)
            {
                throw new ArgumentNullException(paramName, "Symbol entries cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(symbol))
            {
                throw new ArgumentException("Symbol entries cannot be empty or whitespace.", paramName);
            }
        }
    }

    public static void RequireDateRange(DateOnly? from, DateOnly? to)
    {
        if (from is not null && to is not null && from > to)
        {
            throw new ArgumentException("'from' cannot be later than 'to'.");
        }
    }

    public static void RequireDateTimeRange(DateTime? from, DateTime? to)
    {
        if (from is not null && to is not null && from > to)
        {
            throw new ArgumentException("'from' cannot be later than 'to'.");
        }
    }

    public static void RequireUnixRange(long fromUnix, long toUnix)
    {
        if (fromUnix > toUnix)
        {
            throw new ArgumentException("'fromUnix' cannot be later than 'toUnix'.");
        }
    }

    public static void RequirePositive(int? value, string paramName)
    {
        if (value is not null && value <= 0)
        {
            throw new ArgumentException("Value must be greater than zero.", paramName);
        }
    }

    public static void RequirePositive(int value, string paramName)
    {
        if (value <= 0)
        {
            throw new ArgumentException("Value must be greater than zero.", paramName);
        }
    }

    public static void RequireNonNegative(int value, string paramName)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", paramName);
        }
    }

    public static void RequireNonNegative(int? value, string paramName)
    {
        if (value is not null && value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", paramName);
        }
    }

    public static void RequireLimitMax(int? limit, int max, string paramName = "limit")
    {
        RequirePositive(limit, paramName);
        if (limit is not null && limit > max)
        {
            throw new ArgumentException($"Value cannot be greater than {max}.", paramName);
        }
    }

    public static void RequireOffsetMax(int? offset, int max, string paramName = "offset")
    {
        RequireNonNegative(offset, paramName);
        if (offset is not null && offset > max)
        {
            throw new ArgumentException($"Value cannot be greater than {max}.", paramName);
        }
    }

    public static void RequireDefined<TEnum>(TEnum value, string paramName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentException("Value is not a defined enum member.", paramName);
        }
    }

    public static void RequireSections(FundamentalsSection[]? sections)
    {
        if (sections is null)
        {
            return;
        }

        foreach (var section in sections)
        {
            RequireDefined(section, nameof(sections));
        }
    }
}
