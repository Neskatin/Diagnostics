using SecureHive.Diagnostics.Abstractions.Attributes;
namespace SecureHive.Diagnostics.Samples.ConsoleApp;

[ActivityExtensions]
public static partial class TagActivityTags
{
    // Text and boolean values.
    [Tag]
    public const string String = $"{TagsInstrumentation.AssemblyPrefix}.string";

    [Tag(typeof(char))]
    public const string Char = $"{TagsInstrumentation.AssemblyPrefix}.char";

    [Tag(typeof(bool))]
    public const string Boolean = $"{TagsInstrumentation.AssemblyPrefix}.boolean";

    // Integer and floating-point values.
    [Tag(typeof(byte))]
    public const string Byte = $"{TagsInstrumentation.AssemblyPrefix}.byte";

    [Tag(typeof(sbyte))]
    public const string SByte = $"{TagsInstrumentation.AssemblyPrefix}.sbyte";

    [Tag(typeof(short))]
    public const string Int16 = $"{TagsInstrumentation.AssemblyPrefix}.int16";

    [Tag(typeof(ushort))]
    public const string UInt16 = $"{TagsInstrumentation.AssemblyPrefix}.uint16";

    [Tag(typeof(int))]
    public const string Int32 = $"{TagsInstrumentation.AssemblyPrefix}.int32";

    [Tag(typeof(uint))]
    public const string UInt32 = $"{TagsInstrumentation.AssemblyPrefix}.uint32";

    [Tag(typeof(long))]
    public const string Int64 = $"{TagsInstrumentation.AssemblyPrefix}.int64";

    [Tag(typeof(ulong))]
    public const string UInt64 = $"{TagsInstrumentation.AssemblyPrefix}.uint64";

    [Tag(typeof(float))]
    public const string Single = $"{TagsInstrumentation.AssemblyPrefix}.single";

    [Tag(typeof(double))]
    public const string Double = $"{TagsInstrumentation.AssemblyPrefix}.double";

    [Tag(typeof(decimal))]
    public const string Decimal = $"{TagsInstrumentation.AssemblyPrefix}.decimal";

    // Identifiers, dates, times, and enums.
    [Tag(typeof(Guid))]
    public const string Guid = $"{TagsInstrumentation.AssemblyPrefix}.guid";

    [Tag(typeof(DateTime))]
    public const string DateTime = $"{TagsInstrumentation.AssemblyPrefix}.datetime";

    [Tag(typeof(DateTimeOffset))]
    public const string DateTimeOffset = $"{TagsInstrumentation.AssemblyPrefix}.datetime_offset";

    [Tag(typeof(DateOnly))]
    public const string DateOnly = $"{TagsInstrumentation.AssemblyPrefix}.date_only";

    [Tag(typeof(TimeOnly))]
    public const string TimeOnly = $"{TagsInstrumentation.AssemblyPrefix}.time_only";

    [Tag(typeof(TimeSpan))]
    public const string TimeSpan = $"{TagsInstrumentation.AssemblyPrefix}.time_span";

    [Tag(typeof(Uri))]
    public const string Uri = $"{TagsInstrumentation.AssemblyPrefix}.uri";

    [Tag(typeof(DayOfWeek))]
    public const string Enum = $"{TagsInstrumentation.AssemblyPrefix}.enum";

    // Nullable value types; null leaves the existing tag unchanged.
    [Tag(typeof(int?))]
    public const string NullableInt32 = $"{TagsInstrumentation.AssemblyPrefix}.nullable_int32";

    [Tag(typeof(bool?))]
    public const string NullableBoolean = $"{TagsInstrumentation.AssemblyPrefix}.nullable_boolean";

    // Arrays and closed generic collections.
    [Tag(typeof(string[]))]
    public const string StringArray = $"{TagsInstrumentation.AssemblyPrefix}.string_array";

    [Tag(typeof(bool[]))]
    public const string BooleanArray = $"{TagsInstrumentation.AssemblyPrefix}.boolean_array";

    [Tag(typeof(int[]))]
    public const string Int32Array = $"{TagsInstrumentation.AssemblyPrefix}.int32_array";

    [Tag(typeof(long[]))]
    public const string Int64Array = $"{TagsInstrumentation.AssemblyPrefix}.int64_array";

    [Tag(typeof(double[]))]
    public const string DoubleArray = $"{TagsInstrumentation.AssemblyPrefix}.double_array";

    [Tag(typeof(byte[]))]
    public const string ByteArray = $"{TagsInstrumentation.AssemblyPrefix}.byte_array";

    [Tag(typeof(List<string>))]
    public const string StringList = $"{TagsInstrumentation.AssemblyPrefix}.string_list";

    [Tag(typeof(Dictionary<string, string>))]
    public const string StringDictionary = $"{TagsInstrumentation.AssemblyPrefix}.string_dictionary";

    [Tag(typeof(object))]
    public const string Object = $"{TagsInstrumentation.AssemblyPrefix}.object";

    // Repeating the attribute generates overloads for the same tag key.
    [Tag]
    [Tag(typeof(int))]
    [Tag(typeof(Guid))]
    public const string Identifier = $"{TagsInstrumentation.AssemblyPrefix}.identifier";
}
