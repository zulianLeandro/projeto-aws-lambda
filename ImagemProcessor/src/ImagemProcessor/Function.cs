using System.IO;
using Amazon.S3;
using Amazon.S3.Util;
using Amazon.S3.Model;
using Amazon.Lambda.Core;
using SkiaSharp;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace ImagemProcessor.src.ImagemProcessor;

public class Function
{
    public void ResizeImage(Stream originalImageStream, Stream outputImageStream, int width, int height)
    {
        using var originalBitmap = SKBitmap.Decode(originalImageStream);

        // Redimensiona a imagem para a nova altura e largura
        using var resizedBitmap = originalBitmap.Resize(new SKImageInfo(width, height), SKFilterQuality.Medium);

        // Codifica a imagem redimensionada no formato PNG e salva no stream de saída
        using var image = SKImage.FromBitmap(resizedBitmap);
        image.Encode(SKEncodedImageFormat.Png, 100).SaveTo(outputImageStream);
    }
}