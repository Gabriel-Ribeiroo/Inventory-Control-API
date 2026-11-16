namespace Core.Usecases.SampleData;

/// <param name="AdminEmail">E-mail of the user that will be recorded as author of the sample transactions.</param>
public sealed record SeedSampleDataCommand(string? AdminEmail);
