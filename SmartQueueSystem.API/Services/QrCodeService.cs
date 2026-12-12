using Microsoft.EntityFrameworkCore;
using QRCoder;
using SmartQueue.API.Data;
using SmartQueue.API.Exceptions;

namespace SmartQueue.API.Services;

public class QrCodeService(AppDbContext db, IConfiguration config)
{
    public async Task<byte[]> GenerateForOrganizationAsync(long organizationId)
    {
        var qrToken = await db.Organizations
            .Where(o => o.Id == organizationId)
            .Select(o => o.QrToken)
            .FirstOrDefaultAsync() ?? throw Errors.NotFound("Organisation introuvable");

        var content = $"{config["ClientUrl"]}/join/{qrToken}";

        // Niveau de correction H : le QR code reste lisible même abîmé
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.H);
        var png = new PngByteQRCode(data);
        return png.GetGraphic(20);
    }
}