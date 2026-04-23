using System;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
using OpenCvSharp;

namespace DeskGuard
{
    public static class WebcamCapture
    {
        public static BitmapSource Capture()
        {
            try
            {
                using (var capture = new VideoCapture(0))
                {
                    if (!capture.IsOpened()) return null;

                    using (var frame = new Mat())
                    {
                        capture.Read(frame);
                        if (frame.Empty()) return null;

                        // Converter Mat para BitmapSource (WPF)
                        return OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(frame);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao capturar webcam: " + ex.Message);
                return null;
            }
        }
    }
}
