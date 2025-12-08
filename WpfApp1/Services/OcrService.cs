using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Tesseract;

namespace WpfApp1.Services
{
    public class OcrService
    {
        private readonly string _tessDataPath;

        public OcrService()
        {
            // Папка tessdata должна быть рядом с exe иначе всё сломается
            _tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            if (!Directory.Exists(_tessDataPath))
                throw new DirectoryNotFoundException(
                    $"Папка tessdata не найдена: {_tessDataPath}\n" +
                    "Создайте папку tessdata в bin/Debug и положите туда eng.traineddata + rus.traineddata");

            if (!File.Exists(Path.Combine(_tessDataPath, "eng.traineddata")) ||
                !File.Exists(Path.Combine(_tessDataPath, "rus.traineddata")))
                throw new FileNotFoundException("В tessdata нет eng.traineddata или rus.traineddata");
        }

        public async Task<string> ExtractTextFromFileAsync(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();

            if (ext == ".txt")
                return File.ReadAllText(filePath, Encoding.UTF8);
           // Читаемые файлы тесерактом
            if (new[] { ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff" }.Contains(ext))
                return await OcrImage(filePath);

            throw new NotSupportedException($"Формат {ext} не поддерживается");
        }
        // Если проблемы с чтением, то надо чекнуть tesseract.dll + eng.traineddata + rus.traineddata без этого ничего не будет работать. Также можно скачать Nuget - пакеты.
        private async Task<string> OcrImage(string imagePath)
        {
            return await Task.Run(() =>
            {
                using var engine = new TesseractEngine(_tessDataPath, "eng+rus", EngineMode.Default);

                engine.SetVariable("tessedit_char_whitelist",
                    "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
                    "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
                    "0123456789 .,!?;:-–—()[]{}'\"");

                using var img = Pix.LoadFromFile(imagePath);
                using var page = engine.Process(img);

                string text = page.GetText();
                text = Regex.Replace(text, @"\s+", " ").Trim();

                return text;
            });
        }
    }
}
