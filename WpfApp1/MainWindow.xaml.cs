using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using WpfApp1.Services;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseService _databaseService;
        private readonly TranslationService _translationService;
        private readonly OcrService _ocrService;
        private string? _currentFilePath;
        private string? _currentFileName;
        private bool _isTrainingMode = true;

        public MainWindow()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
            _translationService = new TranslationService(_databaseService);
            _ocrService = new OcrService();
            
            // Инициализация словаря при первом запуске
            InitializeDictionaryAsync();
            
            // Инициализация UI после загрузки окна
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateUIForMode();
        }

        private async void InitializeDictionaryAsync()
        {
            try
            {
                await _databaseService.ClearAllWordPairsAsync();
                var initializer = new DictionaryInitializer(_databaseService);
                await initializer.InitializeBasicDictionaryAsync();
                StatusText.Text = "Словарь инициализирован";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Ошибка инициализации: {ex.Message}";
            }
        }

        private void ModeRadio_Checked(object sender, RoutedEventArgs e)
        {
            _isTrainingMode = TrainingModeRadio.IsChecked == true;
            UpdateUIForMode();
        }

        private void UpdateUIForMode()
        {
            // Проверяем, что элементы UI инициализированы
            if (TrainButton == null || LoadFileButton == null || 
                TranslateButton == null || OriginalLabel == null || TranslatedLabel == null ||
                OriginalTextTextBox == null || TranslatedTextTextBox == null || InfoText == null ||
                DownloadButton == null || LoadOriginalFileButton == null || LoadTranslatedFileButton == null)
            {
                return; // Элементы еще не инициализированы
            }

            if (_isTrainingMode)
            {
                // Режим обучения
                TrainButton.IsEnabled = false;
                LoadFileButton.IsEnabled = false;
                TranslateButton.IsEnabled = false;
                LoadOriginalFileButton.IsEnabled = true;
                LoadTranslatedFileButton.IsEnabled = true;
                LoadOriginalFileButton.Visibility = Visibility.Visible;
                LoadTranslatedFileButton.Visibility = Visibility.Visible;
                OriginalLabel.Text = "Оригинальный текст (английский)";
                TranslatedLabel.Text = "Переведенный текст (русский) - для обучения";
                OriginalTextTextBox.IsReadOnly = false;
                TranslatedTextTextBox.IsReadOnly = false;
                TranslatedTextTextBox.Background = System.Windows.Media.Brushes.White;
                InfoText.Text = "Загрузите файлы с английским текстом и его переводом, или введите тексты вручную, затем нажмите 'Обучить систему'";
            }
            else
            {
                // Режим перевода
                TrainButton.IsEnabled = false;
                LoadFileButton.IsEnabled = true;
                TranslateButton.IsEnabled = false;
                LoadOriginalFileButton.IsEnabled = false;
                LoadTranslatedFileButton.IsEnabled = false;
                LoadOriginalFileButton.Visibility = Visibility.Collapsed;
                LoadTranslatedFileButton.Visibility = Visibility.Collapsed;
                OriginalLabel.Text = "Оригинальный текст (английский)";
                TranslatedLabel.Text = "Переведенный текст (русский)";
                OriginalTextTextBox.IsReadOnly = false;
                TranslatedTextTextBox.IsReadOnly = true;
                TranslatedTextTextBox.Background = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(245, 245, 245));
                InfoText.Text = "Загрузите файл или введите текст для перевода на основе обученного словаря";
            }
            
            // Очищаем текстовые поля при смене режима
            OriginalTextTextBox.Text = "";
            TranslatedTextTextBox.Text = "";
            DownloadButton.IsEnabled = false;
        }

        // Загрузка файла для английского текста
        private async void LoadOriginalFileButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*|" +
                         "Все поддерживаемые файлы (*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp)|*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp|" +
                         "Текстовые файлы (*.txt)|*.txt|" +
                         "Изображения PNG (*.png)|*.png|" +
                         "Изображения TIFF (*.tiff;*.tif)|*.tiff;*.tif|" +
                         "Изображения JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                         "Изображения BMP (*.bmp)|*.bmp",
                FilterIndex = 1, // По умолчанию показывать все файлы
                Title = "Выберите файл с английским текстом"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    StatusText.Text = "Загрузка файла...";
                    var text = await _ocrService.ExtractTextFromFileAsync(openFileDialog.FileName);
                    OriginalTextTextBox.Text = text;
                    StatusText.Text = $"Файл загружен: {System.IO.Path.GetFileName(openFileDialog.FileName)}";
                    CheckTrainingReady();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText.Text = "Ошибка загрузки";
                }
            }
        }

        // Загрузка файла для русского текста
        private async void LoadTranslatedFileButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*|" +
                         "Все поддерживаемые файлы (*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp)|*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp|" +
                         "Текстовые файлы (*.txt)|*.txt|" +
                         "Изображения PNG (*.png)|*.png|" +
                         "Изображения TIFF (*.tiff;*.tif)|*.tiff;*.tif|" +
                         "Изображения JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                         "Изображения BMP (*.bmp)|*.bmp",
                FilterIndex = 1, // По умолчанию показывать все файлы
                Title = "Выберите файл с русским переводом"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    StatusText.Text = "Загрузка файла...";
                    var text = await _ocrService.ExtractTextFromFileAsync(openFileDialog.FileName);
                    TranslatedTextTextBox.Text = text;
                    StatusText.Text = $"Файл загружен: {System.IO.Path.GetFileName(openFileDialog.FileName)}";
                    CheckTrainingReady();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText.Text = "Ошибка загрузки";
                }
            }
        }

        // Проверка готовности к обучению
        private void CheckTrainingReady()
        {
            if (!string.IsNullOrWhiteSpace(OriginalTextTextBox.Text) && 
                !string.IsNullOrWhiteSpace(TranslatedTextTextBox.Text))
            {
                TrainButton.IsEnabled = true;
                StatusText.Text = "Тексты готовы для обучения. Нажмите 'Обучить систему'";
            }
            else
            {
                TrainButton.IsEnabled = false;
            }
        }

        // Обработчики изменения текста
        private void OriginalTextTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_isTrainingMode)
            {
                CheckTrainingReady();
            }
        }

        private void TranslatedTextTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_isTrainingMode)
            {
                CheckTrainingReady();
            }
        }

        private async void TrainButton_Click(object sender, RoutedEventArgs e)
        {
            var originalText = OriginalTextTextBox.Text;
            var translatedText = TranslatedTextTextBox.Text;

            if (string.IsNullOrWhiteSpace(originalText) || string.IsNullOrWhiteSpace(translatedText))
            {
                MessageBox.Show("Пожалуйста, введите оба текста для обучения.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                StatusText.Text = "Обучение системы...";
                TrainButton.IsEnabled = false;

                // Итеративное обучение системы на основе пары текстов
                var (learnedCount, qualityPercentage, isQualityAcceptable, iterations) = 
                    await _translationService.LearnFromPairAsync(originalText, translatedText, 0.7, 5);

                var wordCount = (await _databaseService.GetAllWordPairsAsync()).Count;
                
                if (isQualityAcceptable)
                {
                    StatusText.Text = "Обучение завершено";
                    InfoText.Text = $"Система обучена. Изучено пар: {learnedCount}. " +
                                   $"Качество: {qualityPercentage:P0}. Итераций: {iterations}. Всего слов в словаре: {wordCount}";
                    
                    MessageBox.Show($"Система успешно обучена!\n\n" +
                                   $"Изучено пар слов: {learnedCount}\n" +
                                   $"Качество сопоставления: {qualityPercentage:P0}\n" +
                                   $"Количество итераций: {iterations}\n" +
                                   $"Всего слов в словаре: {wordCount}", 
                        "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    StatusText.Text = "Обучение не прошло проверку качества";
                    InfoText.Text = $"Качество сопоставления: {qualityPercentage:P0} (требуется минимум 80%). " +
                                   $"Итераций: {iterations}. Попробуйте предоставить более точные переводы.";
                    
                    MessageBox.Show($"Обучение не прошло проверку качества!\n\n" +
                                   $"Качество сопоставления: {qualityPercentage:P0}\n" +
                                   $"Количество итераций: {iterations}\n" +
                                   $"Требуется минимум: 80%\n\n" +
                                   $"Возможные причины:\n" +
                                   $"• Тексты не соответствуют друг другу\n" +
                                   $"• Слишком много незнакомых слов\n" +
                                   $"• Разный порядок слов в предложениях\n\n" +
                                   $"Попробуйте предоставить более точные переводы.", 
                        "Низкое качество", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обучении: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Ошибка обучения";
            }
            finally
            {
                TrainButton.IsEnabled = true;
            }
        }

        private async void LoadFileButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*|" +
                         "Все поддерживаемые файлы (*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp)|*.txt;*.png;*.tiff;*.tif;*.jpg;*.jpeg;*.bmp|" +
                         "Текстовые файлы (*.txt)|*.txt|" +
                         "Изображения PNG (*.png)|*.png|" +
                         "Изображения TIFF (*.tiff;*.tif)|*.tiff;*.tif|" +
                         "Изображения JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                         "Изображения BMP (*.bmp)|*.bmp",
                FilterIndex = 1, // По умолчанию показывать все файлы
                Title = "Выберите файл для перевода"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    StatusText.Text = "Загрузка файла...";
                    _currentFilePath = openFileDialog.FileName;
                    _currentFileName = System.IO.Path.GetFileName(_currentFilePath);

                    // Проверяем, был ли файл уже обработан
                    var isProcessed = await _databaseService.IsFileProcessedAsync(_currentFilePath);
                    if (isProcessed)
                    {
                        MessageBox.Show("Этот файл уже был обработан ранее.", "Информация", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Извлекаем текст из файла
                    var text = await _ocrService.ExtractTextFromFileAsync(_currentFilePath);
                    OriginalTextTextBox.Text = text;

                    StatusText.Text = $"Файл загружен: {_currentFileName}";
                    InfoText.Text = $"Загружено слов: {_translationService.ExtractWords(text).Count}. Готов к переводу.";
                    TranslateButton.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText.Text = "Ошибка загрузки";
                }
            }
        }

        private async void TranslateButton_Click(object sender, RoutedEventArgs e)
        {
            var originalText = OriginalTextTextBox.Text;
            if (string.IsNullOrWhiteSpace(originalText))
            {
                MessageBox.Show("Пожалуйста, загрузите файл или введите текст для перевода.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                StatusText.Text = "Перевод текста...";
                TranslateButton.IsEnabled = false;

                // Переводим текст
                var translatedText = await _translationService.TranslateWordByWordAsync(originalText);
                TranslatedTextTextBox.Text = translatedText;

                // Сохраняем в историю переводов
                await _databaseService.SaveTranslationHistoryAsync(
                    originalText, 
                    translatedText, 
                    _currentFileName);

                // Сохраняем информацию о файле
                if (!string.IsNullOrEmpty(_currentFilePath))
                {
                    var wordCount = _translationService.ExtractWords(originalText).Count;
                    await _databaseService.SaveProcessedFileAsync(
                        _currentFileName ?? "unknown.txt", 
                        _currentFilePath, 
                        wordCount);
                }

                StatusText.Text = "Перевод завершен";
                DownloadButton.IsEnabled = true;
                InfoText.Text = $"Переведено. Слов в словаре: {(await _databaseService.GetAllWordPairsAsync()).Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переводе: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                StatusText.Text = "Ошибка перевода";
            }
            finally
            {
                TranslateButton.IsEnabled = true;
            }
        }

        private void DownloadButton_Click(object sender, RoutedEventArgs e)
        {
            var translatedText = TranslatedTextTextBox.Text;
            if (string.IsNullOrWhiteSpace(translatedText))
            {
                MessageBox.Show("Нет переведенного текста для сохранения.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Сохранить перевод",
                FileName = _currentFileName != null 
                    ? $"translated_{_currentFileName}" 
                    : "translation.txt"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, translatedText, Encoding.UTF8);
                    MessageBox.Show($"Перевод сохранен в файл: {saveFileDialog.FileName}", 
                        "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                    StatusText.Text = "Перевод сохранен";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
