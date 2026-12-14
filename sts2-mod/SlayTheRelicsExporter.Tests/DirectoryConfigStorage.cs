using System;
using System.IO;
using System.Text;

namespace SlayTheRelicsExporter.Tests;

internal sealed class DirectoryConfigStorage : IConfigStorage
{
    private readonly string _rootDir;

    public DirectoryConfigStorage(string rootDir)
    {
        _rootDir = rootDir;
    }

    public string PathFor(string fileName) => Path.Combine(_rootDir, fileName);

    public bool Exists(string fileName) => File.Exists(PathFor(fileName));

    public string? ReadText(string fileName)
    {
        var path = PathFor(fileName);
        if (!File.Exists(path))
            return null;

        var bytes = File.ReadAllBytes(path);
        var span = bytes.AsSpan();
        var preamble = Encoding.UTF8.Preamble;
        if (span.StartsWith(preamble))
            span = span.Slice(preamble.Length);

        return Encoding.UTF8.GetString(span);
    }

    public bool WriteText(string fileName, string content)
    {
        Directory.CreateDirectory(_rootDir);
        var target = PathFor(fileName);
        var temp = Path.Combine(_rootDir, $".{fileName}.{Guid.NewGuid():N}.tmp");
        try
        {
            using (var fs = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                var bytes = Encoding.UTF8.GetBytes(content ?? "");
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(flushToDisk: true);
            }
            File.Move(temp, target, overwrite: true);
            return true;
        }
        catch
        {
            try
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
            catch
            {
            }
            return false;
        }
    }

    public bool Copy(string fromFileName, string toFileName)
    {
        var src = PathFor(fromFileName);
        if (!File.Exists(src))
            return false;

        Directory.CreateDirectory(_rootDir);
        var dst = PathFor(toFileName);
        File.Copy(src, dst, overwrite: true);
        return true;
    }

    public bool Delete(string fileName)
    {
        var path = PathFor(fileName);
        if (!File.Exists(path))
            return true;

        File.Delete(path);
        return true;
    }
}
