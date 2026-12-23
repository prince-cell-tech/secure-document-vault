namespace SecureDocumentVault.Domain;

public sealed record Argon2Parameters(int MemorySizeKiB, int Iterations, int Parallelism)
{
    /// <summary>Cost used in production. Do not weaken.</summary>
    public static Argon2Parameters Production { get; } = new(64 * 1024, 3, 1);

    /// <summary>Deliberately weak cost, only for tests.</summary>
    public static Argon2Parameters InsecureForTests { get; } = new(1024, 1, 1);
}
