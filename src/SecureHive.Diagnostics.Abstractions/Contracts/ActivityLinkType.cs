namespace SecureHive.Diagnostics.Abstractions.Contracts;

public enum ActivityLinkType
{
    CausedBy = 0,


    ContinuationOf = 1,


    BatchInput = 2,


    RetryOf = 3,


    CompensationFor = 4
}
