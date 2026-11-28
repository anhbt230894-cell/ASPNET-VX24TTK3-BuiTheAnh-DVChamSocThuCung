namespace ChamSocThuCung.Helpers;

public static class ServiceImageUpload
{
    public const long MaxBytes = 5 * 1024 * 1024;

    public static async Task<(string? Path, string? Error)> SaveAsync(
        IFormFile file, string webRoot, CancellationToken cancellationToken)
    {
        if (file.Length <= 0 || file.Length > MaxBytes)
            return (null, "Vui lòng chọn ảnh có dung lượng lớn hơn 0 và không quá 5 MB.");

        var extension = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            return (null, "Chỉ chấp nhận ảnh JPG, PNG hoặc WebP.");

        await using var input = file.OpenReadStream();
        var header = new byte[12];
        var count = await input.ReadAtLeastAsync(header, 12, throwOnEndOfStream: false, cancellationToken);
        var valid = extension switch
        {
            ".jpg" or ".jpeg" => count >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff,
            ".png" => count >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".webp" => count == 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
        if (!valid)
            return (null, "Nội dung tệp không khớp định dạng ảnh. Vui lòng chọn ảnh JPG, PNG hoặc WebP hợp lệ.");

        var directory = System.IO.Path.Combine(webRoot, "images", "services");
        Directory.CreateDirectory(directory);
        var name = Guid.NewGuid().ToString("N") + extension;
        var destination = System.IO.Path.Combine(directory, name);
        try
        {
            await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await output.WriteAsync(header.AsMemory(0, count), cancellationToken);
            await input.CopyToAsync(output, cancellationToken);
        }
        catch
        {
            File.Delete(destination);
            throw;
        }
        return ($"/images/services/{name}", null);
    }
}
