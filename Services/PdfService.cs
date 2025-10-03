using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Extgstate;

namespace DocShare.Services
{
    public class PdfService : IPdfService
    {
        public byte[] AddWatermark(byte[] pdfBytes, string username)
        {
            // Tarih ve saat
            var now = DateTime.Now;
            string date = now.ToString("ddMMyy");
            string time = now.ToString("HHmmss");
            var rnd = new Random();
            string random3 = rnd.Next(100, 999).ToString();

            string watermark = username;
            if (watermark.Length >= 4)
                watermark = watermark.Insert(4,  date + "_" + "KKK" );
            if (watermark.Length >= 18)
                watermark = watermark.Insert(18, "_" + time);
            watermark += random3;

            using var msInput = new MemoryStream(pdfBytes);
            using var msOutput = new MemoryStream();
            using var pdfDoc = new PdfDocument(new PdfReader(msInput), new PdfWriter(msOutput));
            var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            float fontSize = 40;

            int numberOfPages = pdfDoc.GetNumberOfPages();
            for (int i = 1; i <= numberOfPages; i++)
            {
                var page = pdfDoc.GetPage(i);
                var canvas = new PdfCanvas(page);
                var pageSize = page.GetPageSize();

                float pageCenterX = pageSize.GetWidth() / 2;
                float pageCenterY = pageSize.GetHeight() / 2;

                canvas.SaveState();

                // Saydamlık
                var gs = new PdfExtGState().SetFillOpacity(0.3f);
                canvas.SetExtGState(gs);
                canvas.SetFillColor(ColorConstants.GRAY);

                // 45 derece açı
                float angle = 45f * (float)Math.PI / 180f;
                float cos = (float)Math.Cos(angle);
                float sin = (float)Math.Sin(angle);

                // Metin ölçüsü
                float textWidth = font.GetWidth(watermark, fontSize);
                float textHeight = fontSize;

                // Metni tam ortalamak için offset
                float tx = pageCenterX - (textWidth / 2 * cos) - (textHeight / 2 * -sin);
                float ty = pageCenterY - (textWidth / 2 * sin) - (textHeight / 2 * cos);

                canvas.BeginText();
                canvas.SetFontAndSize(font, fontSize);
                canvas.SetTextMatrix(cos, sin, -sin, cos, tx, ty);
                canvas.ShowText(watermark);
                canvas.EndText();

                canvas.RestoreState();
            }

            pdfDoc.Close();
            return msOutput.ToArray();
        }
    }
}










//using iText.IO.Font.Constants;
//using iText.Kernel.Colors;
//using iText.Kernel.Font;
//using iText.Kernel.Pdf;
//using iText.Kernel.Pdf.Canvas;
//using iText.Kernel.Pdf.Extgstate;
//using System;
//using System.IO;
//using static System.Net.Mime.MediaTypeNames;

//namespace DocShare.Services
//{
//    public class PdfService : IPdfService
//    {
//        public byte[] AddWatermark(byte[] pdfBytes, string username)
//        {
//            // Tarih ve zaman
//            var now = DateTime.Now;
//            string date = now.ToString("ddMMyy");       // gün, ay, yıl
//            string time = now.ToString("HHmmss");       // saat, dakika, saniye

//            // Random 3 haneli sayı
//            var rnd = new Random();
//            string random3 = rnd.Next(100, 999).ToString();

//            // Kullanıcı adı kuralları
//            string watermark = username;
//            if (username.Length >= 4)
//                watermark = username.Insert(3, date + "KKK");   // 4. karakterden sonra tarih + KKK
//            if (username.Length >= 8)
//                watermark = watermark.Insert(7, time);         // 8. karakterden sonra saat

//            // watermarkText artık: kullanıcıadı + tarih + KKK + saat + random3 (opsiyonel eklenebilir)
//            watermark += random3;

//            using var msInput = new MemoryStream(pdfBytes);
//            using var msOutput = new MemoryStream();
//            using var pdfDoc = new PdfDocument(new PdfReader(msInput), new PdfWriter(msOutput));
//            int numberOfPages = pdfDoc.GetNumberOfPages();


//            for (int i = 1; i <= numberOfPages; i++)
//            {
//                var page = pdfDoc.GetPage(i);
//                var canvas = new PdfCanvas(page);
//                var pageSize = page.GetPageSize();

//                var font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
//                canvas.SaveState();

//                // Saydamlık
//                var gs = new PdfExtGState().SetFillOpacity(0.3f);
//                canvas.SetExtGState(gs);
//                canvas.SetFillColor(ColorConstants.GRAY);

//                canvas.BeginText();
//                canvas.SetFontAndSize(font, 50);

//                // Çapraz dönüşüm ve ortalama
//                float angle = 45; // derece
//                float radians = angle * (float)Math.PI / 180;

//                float textWidth = font.GetWidth(watermark, 50);
//                float textHeight = 50;

//                float centerX = pageSize.GetWidth() / 2;
//                float centerY = pageSize.GetHeight() / 2;

//                // Offset ile ortalama
//                float offsetX = (float)(textWidth / 2 * Math.Cos(radians));
//                float offsetY = (float)(textHeight / 2 * Math.Sin(radians));

//                canvas.SetTextMatrix(
//                    (float)Math.Cos(radians),
//                    (float)Math.Sin(radians),
//                    -(float)Math.Sin(radians),
//                    (float)Math.Cos(radians),
//                    centerX - offsetX,
//                    centerY - offsetY
//                );

//                canvas.ShowText(watermark);
//                canvas.EndText();
//                canvas.RestoreState();
//            }



//            pdfDoc.Close();
//            return msOutput.ToArray();
//        }
//    }
//}






