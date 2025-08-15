using Xunit;
using SkiaSharp;
using System.IO;
using ImagemProcessor.src.ImagemProcessor;

public class ImageProcessorTests
{
    [Fact]
    public void ResizeImage_Should_Return_Smaller_Image()
    {
        // GIVEN: Uma imagem de teste (uma simples imagem de 100x100 pixels)
        using var originalBitmap = new SKBitmap(100, 100);
        using var originalStream = new MemoryStream();
        using (var image = SKImage.FromBitmap(originalBitmap))
        {
            image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(originalStream);
        }
        originalStream.Position = 0;

        // WHEN: A imagem é redimensionada para 50x50 pixels
        var newWidth = 50;
        var newHeight = 50;
        using var resizedStream = new MemoryStream();
        var processor = new Function(); // Instancia a classe que vamos criar no proximo passo
        processor.ResizeImage(originalStream, resizedStream, newWidth, newHeight);

        // THEN: O stream de saída não deve estar vazio e a nova imagem deve ter as dimensões corretas
        Assert.True(resizedStream.Length > 0);
        using (var resizedImage = SKBitmap.Decode(resizedStream.ToArray()))
        {
            Assert.Equal(newWidth, resizedImage.Width);
            Assert.Equal(newHeight, resizedImage.Height);
        }
    }
}