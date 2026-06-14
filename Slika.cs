using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;

public class Slika
{
    public static byte[] ObradiSliku(string file)
    {
        Logger.Log($"Rad API: {file}");
        byte[] slika;
        string path = Path.Combine("Slike", file);

        ColorMatrix red = new ColorMatrix((float)1, (float)0, (float)0, (float)0,
                                        (float)0, (float)0, (float)0, (float)0,
                                        (float)0, (float)0, (float)0, (float)0,
                                        (float)0, (float)0, (float)0, (float)0,
                                        (float)0, (float)0, (float)0, (float)0);
        ColorMatrix blue = new ColorMatrix((float)0, (float)1, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0);
        ColorMatrix green = new ColorMatrix((float)0, (float)0, (float)1, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0);
        ColorMatrix yellow = new ColorMatrix((float)1, (float)0, (float)1, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0);
        ColorMatrix purple = new ColorMatrix((float)1, (float)1, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0);
        ColorMatrix cyan = new ColorMatrix((float)0, (float)1, (float)1, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0,
                                            (float)0, (float)0, (float)0, (float)0);

        byte[] slikaPolja = File.ReadAllBytes(path);

        using Image original = Image.Load(slikaPolja);
        using MemoryStream ms = new MemoryStream();

        using Image gif = original.Clone(x => x.Filter(red));
        gif.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;

        using Image frame1 = original.Clone(x => x.Filter(green));
        frame1.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame1.Frames.RootFrame);

        using Image frame2 = original.Clone(x => x.Filter(blue));
        frame2.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame2.Frames.RootFrame);

        using Image frame3 = original.Clone(x => x.Filter(red));
        frame3.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame3.Frames.RootFrame);

        using Image frame4 = original.Clone(x => x.Filter(yellow));
        frame4.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame4.Frames.RootFrame);

        using Image frame5 = original.Clone(x => x.Filter(purple));
        frame5.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame5.Frames.RootFrame);

        using Image frame6 = original.Clone(x => x.Filter(cyan));
        frame6.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = 50;
        gif.Frames.AddFrame(frame6.Frames.RootFrame);



        gif.Metadata.GetGifMetadata().RepeatCount = 0;
        gif.SaveAsGif(ms);
        slika = ms.ToArray();

        return slika;
    }

    public static Task<byte[]> ObradiAsync(string path)
    {
        return Task.Run(() => ObradiSliku(path));
    }
}