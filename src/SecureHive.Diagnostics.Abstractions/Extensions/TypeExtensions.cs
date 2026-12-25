namespace SecureHive.Diagnostics.Abstractions.Extensions;

public static class TypeExtensions
{
    public static string GetFriendlyName(this Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (Nullable.GetUnderlyingType(type) is { } underlyingType)
            return $"{underlyingType.GetFriendlyName()}?";

        if (type.IsArray)
            return $"{type.GetElementType()!.GetFriendlyName()}[{new string(',', type.GetArrayRank() - 1)}]";

        return type switch
        {
            _ when type == typeof(void) => "void",
            _ when type == typeof(object) => "object",
            _ when type == typeof(bool) => "bool",
            _ when type == typeof(byte) => "byte",
            _ when type == typeof(sbyte) => "sbyte",
            _ when type == typeof(short) => "short",
            _ when type == typeof(ushort) => "ushort",
            _ when type == typeof(int) => "int",
            _ when type == typeof(uint) => "uint",
            _ when type == typeof(long) => "long",
            _ when type == typeof(ulong) => "ulong",
            _ when type == typeof(nint) => "nint",
            _ when type == typeof(nuint) => "nuint",
            _ when type == typeof(float) => "float",
            _ when type == typeof(double) => "double",
            _ when type == typeof(decimal) => "decimal",
            _ when type == typeof(char) => "char",
            _ when type == typeof(string) => "string",
            _ when type.IsGenericType =>
                $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(GetFriendlyName))}>",
            _ => type.Name,
        };
    }
}
