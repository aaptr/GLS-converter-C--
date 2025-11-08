using ClosedXML.Excel; // Для Excel
using CsvHelper; // Для CSV
using CsvHelper.Configuration;
using System.Data;
using System.Diagnostics; // Для "Показать файл"
using System.Globalization;
using System.IO;

namespace GLC_converter
{
    public partial class Form1 : Form
    {
        // Глобальные переменные для хранения путей
        private string inputFilePath = "";
        private string outputFolderPath = "";
        private string lastConvertedFilePath = "";

        public Form1()
        {
            InitializeComponent(); // Этот метод создает все, что вы нарисовали в дизайнере
        }

        private void btnSelectInput_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    inputFilePath = ofd.FileName;
                    outputFolderPath = Path.GetDirectoryName(inputFilePath);

                    // Помещаем текст в наши TextBox'ы
                    txtInputFile.Text = inputFilePath;
                    txtOutputFolder.Text = outputFolderPath;

                    // Прячем кнопку "Показать файл" при выборе нового
                    btnShowFile.Visible = false;
                    lastConvertedFilePath = "";
                }
            }
        }

        private void btnSelectOutput_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    outputFolderPath = fbd.SelectedPath;
                    txtOutputFolder.Text = outputFolderPath;
                }
            }
        }

        // 'async' позволяет приложению не зависать во время конвертации
        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inputFilePath) || string.IsNullOrEmpty(outputFolderPath))
            {
                MessageBox.Show("Пожалуйста, выберите исходный файл и папку для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnStart.Text = "В работе...";
            btnStart.Enabled = false;
            btnShowFile.Visible = false;

            try
            {
                // Запускаем тяжелую работу в отдельном потоке
                await Task.Run(() => ConvertFile());

                MessageBox.Show($"Файл успешно сконвертирован и сохранен как:\n{lastConvertedFilePath}", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnShowFile.Visible = true; // Показываем кнопку
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnStart.Text = "Старт";
                btnStart.Enabled = true;
            }
        }

        private void btnShowFile_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lastConvertedFilePath) && File.Exists(lastConvertedFilePath))
            {
                // Команда 'explorer /select, <путь>' для Windows
                Process.Start("explorer.exe", $"/select,\"{lastConvertedFilePath}\"");
            }
        }

        // --- Основная логика конвертации ---
        private void ConvertFile()
        {
            var outputFileName = $"{Path.GetFileNameWithoutExtension(inputFilePath)}_converted.xlsx";
            lastConvertedFilePath = Path.Combine(outputFolderPath, outputFileName);

            var targetColumns = new[] {
                "Nr_klienta", "Odbiorca pobrania", "Nr listu przewozowego (przesyłki)",
                "Data listu przewozowego (nadania)", "Kwota pobrania (COD)",
                "Data skutecznego doręczenia przesyłki", "Odbiorca przesyłki",
                "Kod pocztowy", "Miejscowość", "Ulica",
                "Pole 'zawartość' w programie Unisoft-Klient", "Zbiorczy przelew",
                "Data zbiorczego przelew", "Nr rozliczenia (WY)", "Waluta"
            };

            // --- НОВЫЙ БЛОК: Определение 1-based индексов колонок ---
            // +1 в конце, потому что ClosedXML начинает счет колонок с 1 (A=1),
            // а Array.IndexOf() начинает с 0.

            int colKwota = Array.IndexOf(targetColumns, "Kwota pobrania (COD)") + 1;
            int colRef = Array.IndexOf(targetColumns, "Pole 'zawartość' w programie Unisoft-Klient") + 1;
            int colNazwa = Array.IndexOf(targetColumns, "Odbiorca przesyłki") + 1;
            int colWaluta = Array.IndexOf(targetColumns, "Waluta") + 1;

            // Проверка, что мы не ошиблись в именах (если вернется -1, то +1 даст 0)
            if (colKwota == 0 || colRef == 0 || colNazwa == 0 || colWaluta == 0)
            {
                throw new Exception("Критическая ошибка: не удалось найти одну из целевых колонок в массиве targetColumns. Проверьте имена.");
            }
            // --- КОНЕЦ НОВОГО БЛОКА ---


            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                HasHeaderRecord = true,
            };

            using (var reader = new StreamReader(inputFilePath))
            using (var csv = new CsvReader(reader, config))
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Data");

                // Запись заголовков XLSX (Этот код в порядке)
                for (int i = 0; i < targetColumns.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = targetColumns[i];
                }

                // Чтение и пропуск строк
                csv.Read();
                csv.ReadHeader();
                csv.Read(); // Пропускаем "проверочную" строку

                int currentRow = 2; // Начинаем запись в Excel со строки 2

                while (csv.Read())
                {
                    string kwotaCodStr = csv.GetField<string>("Kwota COD");
                    string refStr = csv.GetField<string>("Ref.");
                    string nazwaOdbiorcy = csv.GetField<string>("Nazwa odbiorcy");

                    decimal kwotaCod = 0;
                    string cleanedKwotaStr = kwotaCodStr.Replace(',', '.').Replace(" ", "");
                    decimal.TryParse(cleanedKwotaStr, NumberStyles.Any, CultureInfo.InvariantCulture, out kwotaCod);

                    // --- ИСПРАВЛЕННЫЙ БЛОК ЗАПИСИ ---
                    // Теперь мы используем числовые индексы (colKwota, colRef...), а не строки
                    ws.Cell(currentRow, colKwota).Value = Math.Abs(kwotaCod);
                    ws.Cell(currentRow, colRef).Value = refStr;
                    ws.Cell(currentRow, colNazwa).Value = nazwaOdbiorcy;
                    ws.Cell(currentRow, colWaluta).Value = "PLN";
                    // --- КОНЕЦ ИСПРАВЛЕННОГО БЛОКА ---

                    currentRow++;
                }

                workbook.SaveAs(lastConvertedFilePath);
            }
        }
    }
}