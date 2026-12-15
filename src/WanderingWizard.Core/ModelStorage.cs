namespace WanderingWizard.Core;

public sealed class InsufficientModelStorageException : IOException;
public static class ModelStorage
{
    public const long ReserveBytes = 32 * 1024 * 1024;
    public static void EnsureAvailable(long modelBytes, long availableBytes)
    {
        if (modelBytes <= 0 || availableBytes < 0) throw new ArgumentOutOfRangeException(nameof(modelBytes));
        if (availableBytes < modelBytes || availableBytes - modelBytes < ReserveBytes) throw new InsufficientModelStorageException();
    }
}
