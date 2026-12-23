using System.Text;
using Syncfusion.Compression.Zip;

namespace ProtectOfficeDocuments.Protection;

/// <summary>
/// Encrypts an existing zip with AES-256. Decrypting writes a zip that holds a single image back to
/// that image file, and any other zip to a folder.
/// </summary>
public class ZipProtection : IDocumentProtection
{
    public void Protect(string inputPath, string outputPath, string password)
    {
        if (!IsUnprotected(inputPath))
            throw new InvalidOperationException("The zip file is already password-protected or is damaged.");

        using ZipArchive archive = new();
        archive.Open(inputPath);
        SaveProtected(archive, outputPath, password);
    }

    public void Unprotect(string inputPath, string outputPath, string password)
    {
        using ZipArchive archive = OpenProtected(inputPath, password);

        if (IsSingleImage(archive))
        {
            File.WriteAllBytes(outputPath, ReadItem(archive[0]));
            return;
        }

        if (File.Exists(outputPath) || Directory.Exists(outputPath))
            throw new IOException($"The output folder already exists: {outputPath}");

        // Extract to a temporary folder first, so a failure does not leave some of the files behind.
        string temp = outputPath + "." + Path.GetRandomFileName();
        Directory.CreateDirectory(temp);
        try
        {
            for (int i = 0; i < archive.Count; i++)
                Extract(archive[i], temp);
            Directory.Move(temp, outputPath);
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, true);
        }
    }

    /// <summary>An empty extension means the output is a folder.</summary>
    public string GetOutputExtension(string inputPath, string password, bool decrypt)
    {
        if (!decrypt)
            return ".zip";

        using ZipArchive archive = OpenProtected(inputPath, password);
        return IsSingleImage(archive) ? Path.GetExtension(archive[0].ItemName) : string.Empty;
    }

    /// <summary>Saves the archive to the output path, encrypted with AES-256.</summary>
    internal static void SaveProtected(ZipArchive source, string outputPath, string password)
    {
        // Syncfusion 36.1.28 writes weak ZipCrypto, even when AES-256 is requested, for items that
        // were just added. Saving the archive and opening it again before Protect gives real AES-256.
        // The unprotected copy stays in memory only.
        using MemoryStream plain = new();
        source.Save(plain, false);
        plain.Position = 0;

        using ZipArchive archive = new();
        archive.Open(plain, false);
        archive.Protect(password, EncryptionAlgorithm.AES256);
        archive.Save(outputPath);
    }

    private static bool IsSingleImage(ZipArchive archive) =>
        archive.Count == 1 &&
        !archive[0].ItemName.Contains('/') && !archive[0].ItemName.Contains('\\') &&
        ImageProtection.ImageExtensions.Contains(Path.GetExtension(archive[0].ItemName).ToLowerInvariant());

    private static ZipArchive OpenProtected(string path, string password)
    {
        if (IsUnprotected(path))
            throw new InvalidOperationException("The zip file is not password-protected.");

        // AES entries made by Syncfusion store 0 as the CRC (the AE-2 zip format), and its own
        // CRC check then rejects them. Turn that check off; ReadItem checks any CRC that is stored.
        ZipArchive archive = new() { CheckCrc = false };
        archive.Open(path, password);
        return archive;
    }

    // True when every item can be read without a password.
    private static bool IsUnprotected(string path)
    {
        try
        {
            using ZipArchive archive = new();
            archive.Open(path);
            for (int i = 0; i < archive.Count; i++)
                ReadItem(archive[i]);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static byte[] ReadItem(ZipArchiveItem item)
    {
        using MemoryStream data = new();
        if (item.DataStream is not null)
        {
            item.DataStream.Position = 0;
            item.DataStream.CopyTo(data);
        }

        byte[] bytes = data.ToArray();
        if (item.Crc32 != 0 && Crc32(bytes) != item.Crc32)
            throw new InvalidDataException($"CRC check failed for '{item.ItemName}'.");
        return bytes;
    }

    // Entry names come from the zip file, so they must not reach outside the output folder.
    private static void Extract(ZipArchiveItem item, string folder)
    {
        string name = DecodeName(item.ItemName);
        string root = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
        string target = Path.GetFullPath(Path.Combine(folder, name));
        if (name.Contains(':') || !target.StartsWith(root, StringComparison.Ordinal))
            throw new InvalidDataException($"Unsafe file name in the zip: {name}");

        if (name.EndsWith('/') || name.EndsWith('\\'))
        {
            Directory.CreateDirectory(target);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        using FileStream file = new(target, FileMode.CreateNew);
        file.Write(ReadItem(item));
    }

    // Syncfusion 36.1.28 returns each byte of a UTF-8 file name as a separate character.
    private static string DecodeName(string name)
    {
        if (name.Any(c => c > 0xFF))
            return name;

        try
        {
            return new UTF8Encoding(false, true).GetString(Encoding.Latin1.GetBytes(name));
        }
        catch (DecoderFallbackException)
        {
            return name;
        }
    }

    private static uint Crc32(byte[] data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in data)
        {
            crc ^= value;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc >> 1) ^ (0xEDB88320u & (0u - (crc & 1)));
        }

        return ~crc;
    }
}
