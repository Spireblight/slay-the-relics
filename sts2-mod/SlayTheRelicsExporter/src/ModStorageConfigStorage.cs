using MegaCrit.Sts2.Core.Modding;

namespace SlayTheRelicsExporter;

internal sealed class ModStorageConfigStorage : IConfigStorage
{
    private readonly ModStorage _storage;

    public ModStorageConfigStorage(ModStorage storage)
    {
        _storage = storage;
    }

    public bool Exists(string fileName) => _storage.Exists(fileName);

    public string? ReadText(string fileName) => _storage.ReadText(fileName);

    public bool WriteText(string fileName, string content) => _storage.WriteText(fileName, content);

    public bool Copy(string fromFileName, string toFileName) => _storage.Copy(fromFileName, toFileName);

    public bool Delete(string fileName) => _storage.Delete(fileName);
}
