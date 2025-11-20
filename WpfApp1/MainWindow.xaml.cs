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
            if (LoadTrainingButton == null || TrainButton == null || LoadFileButton == null || 
                TranslateButton == null || OriginalLabel == null || TranslatedLabel == null ||
                OriginalTextTextBox == null || TranslatedTextTextBox == null || InfoText == null ||
                DownloadButton == null)
            {
                return; // Элементы еще не инициализированы
            }

            if (_isTrainingMode)
            {
                // Режим обучения
                LoadTrainingButton.IsEnabled = true;
                TrainButton.IsEnabled = false;
                LoadFileButton.IsEnabled = false;
                TranslateButton.IsEnabled = false;
                OriginalLabel.Text = "Оригинальный текст (английский)";
                TranslatedLabel.Text = "Переведенный текст (русский) - для обучения";
                OriginalTextTextBox.IsReadOnly = false;
                TranslatedTextTextBox.IsReadOnly = false;
                TranslatedTextTextBox.Background = System.Windows.Media.Brushes.White;
                InfoText.Text = "Вставьте оригинальный английский текст слева и его перевод справа, затем нажмите 'Обучить систему'";
            }
            else
            {
                // Режим перевода
                LoadTrainingButton.IsEnabled = false;
                TrainButton.IsEnabled = false;
                LoadFileButton.IsEnabled = true;
                TranslateButton.IsEnabled = false;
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

        private void LoadTrainingButton_Click(object sender, RoutedEventArgs e)
        {
            // В режиме обучения пользователь вставляет тексты вручную
            // Просто проверяем, что тексты введены
            if (string.IsNullOrWhiteSpace(OriginalTextTextBox.Text) || 
                string.IsNullOrWhiteSpace(TranslatedTextTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите оригинальный текст слева и переведенный текст справа.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TrainButton.IsEnabled = true;
            StatusText.Text = "Тексты готовы для обучения. Нажмите 'Обучить систему'";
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

                // Обучаем систему на основе пары текстов
                var learnedCount = await _translationService.LearnFromPairAsync(originalText, translatedText);

                var wordCount = (await _databaseService.GetAllWordPairsAsync()).Count;
                StatusText.Text = "Обучение завершено";
                InfoText.Text = $"Система обучена. Изучено пар: {learnedCount}. Всего слов в словаре: {wordCount}";
                
                MessageBox.Show("Система успешно обучена на основе предоставленных текстов!", 
                    "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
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
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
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