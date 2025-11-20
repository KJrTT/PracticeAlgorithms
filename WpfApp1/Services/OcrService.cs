using System.IO;
using System.Text;

namespace WpfApp1.Services
{
    
    public class OcrService
    {
        
        public async Task<string> ExtractTextFromFileAsync(string filePath)
        {
            try
            {
                
                var extension = Path.GetExtension(filePath).ToLower();
                
                if (extension == ".txt")
                {
                    
                    return await File.ReadAllTextAsync(filePath, Encoding.UTF8);
                }
                else
                {
                    
                    throw new NotSupportedException($"Формат файла {extension} не поддерживается. Используйте .txt файлы.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при чтении файла: {ex.Message}", ex);
            }
        }

        
        public async Task<string> ExtractTextFromImageAsync(string imagePath)
        {
            // Использовать tesseract для изображение, проверить произоводительность, если все плохо использовать IronOCR. Сделать проверку на правильность формата и лучше всего использовать TIFF или PNG
            await Task.CompletedTask;
            return string.Empty;
        }
    }
}

