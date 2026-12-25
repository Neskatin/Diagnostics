using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SecureHive.Diagnostics.Samples.ConsoleApp;

internal sealed class TagsSampleService(ILogger<TagsSampleService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(20));

        do
        {
            using var activity = TagsInstrumentation.StartActivity<TagsSampleService>();

            // Text and boolean values.
            activity.SetStringTag("Hello, telemetry!");
            activity.SetCharTag('A');
            activity.SetBooleanTag(true);

            // Integer and floating-point values.
            activity.SetByteTag((byte)42);
            activity.SetSByteTag((sbyte)-42);
            activity.SetInt16Tag((short)-1234);
            activity.SetUInt16Tag((ushort)1234);
            activity.SetInt32Tag(-123456);
            activity.SetUInt32Tag(123456U);
            activity.SetInt64Tag(-1234567890L);
            activity.SetUInt64Tag(1234567890UL);
            activity.SetSingleTag(3.14F);
            activity.SetDoubleTag(3.141592653589793);
            activity.SetDecimalTag(123.45M);

            // Identifiers, dates, times, and enums.
            var now = DateTimeOffset.UtcNow;
            var identifier = Guid.Parse("01234567-89ab-cdef-0123-456789abcdef");
            activity.SetGuidTag(identifier);
            activity.SetDateTimeTag(now.UtcDateTime);
            activity.SetDateTimeOffsetTag(now);
            activity.SetDateOnlyTag(DateOnly.FromDateTime(now.UtcDateTime));
            activity.SetTimeOnlyTag(TimeOnly.FromDateTime(now.UtcDateTime));
            activity.SetTimeSpanTag(TimeSpan.FromMilliseconds(250));
            activity.SetUriTag(new Uri("https://example.com/tags"));
            activity.SetEnumTag(DayOfWeek.Monday);

            // Null leaves the previously assigned values unchanged.
            activity.SetNullableInt32Tag(42);
            activity.SetNullableInt32Tag(null);
            activity.SetNullableBooleanTag(true);
            activity.SetNullableBooleanTag(null);

            // Arrays and closed generic collections.
            activity.SetStringArrayTag(
                [
                    "alpha",
                    "beta",
                    "gamma"
                ]
            );
            activity.SetBooleanArrayTag(
                [
                    true,
                    false,
                    true
                ]
            );
            activity.SetInt32ArrayTag(
                [
                    1,
                    2,
                    3
                ]
            );
            activity.SetInt64ArrayTag(
                [
                    100L,
                    200L,
                    300L
                ]
            );
            activity.SetDoubleArrayTag(
                [
                    1.5,
                    2.5,
                    3.5
                ]
            );
            activity.SetByteArrayTag(
                [
                    0x01,
                    0x02,
                    0xFF
                ]
            );
            activity.SetStringListTag(
                [
                    "first",
                    "second"
                ]
            );
            activity.SetStringDictionaryTag(
                new()
                {
                    ["environment"] = "sample",
                    ["region"] = "local",
                }
            );
            activity.SetObjectTag(
                new
                {
                    Name = "sample",
                    Count = 3
                }
            );

            // All three overloads target the same key; the last value is retained.
            activity.SetIdentifierTag("sample-42");
            activity.SetIdentifierTag(42);
            activity.SetIdentifierTag(identifier);

            logger.LogInformation("Tag sample activity created. Trace ID: {TraceId}", activity?.TraceId);
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
