namespace Testbed.Core;

/// <summary>A customer read from an import file.</summary>
/// <param name="Name">Display name, for example "Smith, John".</param>
/// <param name="Email">Contact address.</param>
/// <param name="City">City of residence.</param>
public sealed record Customer(string Name, string Email, string City);