using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.IO;

namespace pract_17
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string fileContent = "";
        private string[] fileContent2;
        public MainWindow()
        {
            InitializeComponent();
            Task1Content.Visibility = Visibility.Collapsed;
            Task2Content.Visibility = Visibility.Collapsed;
            Task3Content.Visibility = Visibility.Collapsed;
            Task4Content.Visibility = Visibility.Collapsed;
            LoadFile();
            txtTask.Text = "Введите букву для сортировки:";
        }
        private void ResetMenuChecks()      //очистка меню
        {
            Task1MenuItem.IsChecked = false;
            Task2MenuItem.IsChecked = false;
            Task3MenuItem.IsChecked = false;
            Task4MenuItem.IsChecked = false;
        }
        private void LoadFile()    //чтение из файла
        {
            try
            {
                if (File.Exists("text.txt"))
                {
                    fileContent = File.ReadAllText("text.txt");
                    txtFileContent.Text = fileContent;
                }
                else
                {
                    txtFileContent.Text = "Файл text.txt не найден!";
                }
            }
            catch (Exception ex)
            {
                txtFileContent.Text = $"Ошибка при чтении файла: {ex}";
            }
            try
            {
                if (File.Exists("text3.txt"))
                {
                    fileContent2 = File.ReadAllLines("text3.txt");
                    foreach (string line in fileContent2)
                    {
                        txtFileContent2.Text += line + '\n';
                    }
                }
                else
                {
                    txtFileContent2.Text = "Файл text3.txt не найден!";
                }
            }
            catch (Exception ex)
            {
                txtFileContent2.Text = $"Ошибка при чтении файла: {ex}";
            }
        }
        private void Task1MenuItem_Click(object sender, RoutedEventArgs e)      //выбор 1 задания в меню
        {
            ResetMenuChecks();
            Task1MenuItem.IsChecked = true;
            Task2Content.Visibility = Visibility.Collapsed;
            Task3Content.Visibility = Visibility.Collapsed;
            Task4Content.Visibility = Visibility.Collapsed;
            Task1Content.Visibility = Visibility.Visible;
        }

        private void Task2MenuItem_Click(object sender, RoutedEventArgs e)      //выбор 2 задания в меню
        {
            ResetMenuChecks();
            Task2MenuItem.IsChecked = true;
            Task1Content.Visibility = Visibility.Collapsed;
            Task3Content.Visibility = Visibility.Collapsed;
            Task4Content.Visibility = Visibility.Collapsed;
            Task2Content.Visibility = Visibility.Visible;
        }

        private void Task3MenuItem_Click(object sender, RoutedEventArgs e)
        {
            ResetMenuChecks();
            Task1MenuItem.IsChecked = true;
            Task2Content.Visibility = Visibility.Collapsed;
            Task1Content.Visibility = Visibility.Collapsed;
            Task4Content.Visibility = Visibility.Collapsed;
            Task3Content.Visibility = Visibility.Visible;
        }

        private void Task4MenuItem_Click(object sender, RoutedEventArgs e)
        {
            ResetMenuChecks();
            Task1MenuItem.IsChecked = true;
            Task2Content.Visibility = Visibility.Collapsed;
            Task3Content.Visibility = Visibility.Collapsed;
            Task1Content.Visibility = Visibility.Collapsed;
            Task4Content.Visibility = Visibility.Visible;
        }
        private void MenuItem_Click(object sender, RoutedEventArgs e)        //'выход' в меню
        {
            Close();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)       //кнопка для 1 задания
        {
            string searchWord = txtSearchWord.Text.Trim().ToLower();
            if (string.IsNullOrWhiteSpace(searchWord))      //проверка на входные данные
            {
                lblResult.Text = "Ошибка, введите слово для поиска!";
                return;
            }
            string text = fileContent.ToLower();
            var cleanChars = text.Select(ch => char.IsLetterOrDigit(ch) ? ch : ' ');
            text = new string(cleanChars.ToArray());
            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int count = words.Count(w => w == searchWord);
            lblResult.Text = $"Были найдены {count} вхождения (ий) поискового запроса '{searchWord}'";
        }

        private void btnProcess_Click(object sender, RoutedEventArgs e)     //кнопка для 2 задания
        {
            string text = txtArrayInput.Text;
            string[] inputArray = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (inputArray.Length == 0)      //проверка на входные данные
            {
                lblStatus.Text = "Ошибка, введите хотя бы одну строку!";
                return;
            }
            char[] digits = inputArray.SelectMany(line => line.Where(ch => char.IsDigit(ch))).ToArray();
            int totalDigits = digits.Length;
            string textDigits = string.Join(", ", digits);
            txtDigitsResult.Text = $"Количество цифыр в массиве: {totalDigits}\nЦифры: {textDigits}";   //пункт А
            string[] parts = text.Split(new[] { '/' }, 2);
            string textBeforeSlash = parts[0].Trim();
            txtBeforSlash.Text = textBeforeSlash.Trim();        //пункт Б
            string textAfterSlash = "";
            if (parts.Length > 1)
            {
                textAfterSlash = parts[1];
            }
            var invertedChars = textAfterSlash.Select(ch => char.IsUpper(ch) ? char.ToLower(ch) : char.ToUpper(ch));
            string textResult = new string(invertedChars.ToArray()).Trim();
            txtAfterSlash.Text = textResult;        //пункт В
            string chagedText = parts[0] + textResult;
            try
            {
                File.WriteAllText("text2.txt", chagedText);     //запись в файл
                lblStatus.Text = "Измененный массив записан в файл: text2.txt";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка при записи в файл: {ex}";
            }
        }

        private void btnProcess2_Click(object sender, RoutedEventArgs e)        //кнопка для задания 3
        {
            lblStatus2.Text = string.Empty;
            txtResult.Text = string.Empty;
            string text = txtArrayInput2.Text;
            string[] inputArray = text.Split(new[] { ", ", " ", ";"}, StringSplitOptions.RemoveEmptyEntries);
            if (inputArray.Length == 0)      //проверка на входные данные
            {
                lblStatus2.Text = "Ошибка, введите массив из чисел!";
                return;
            }
            List<double> numbers = new List<double>();
            foreach (string item in inputArray)
            {
                string cleanItem = item.Trim().Replace('.', ',');
                if (!string.IsNullOrWhiteSpace(cleanItem))
                {
                    if (double.TryParse(cleanItem, out double num))
                    {
                        numbers.Add(num);
                    }
                    else
                    {
                        lblStatus2.Text = "Ошибка, введите массив из чисел в числовом формате!\nНе забудте разделитель ';'!";
                        return;
                    }
                }
            }
            //пункт a
            txtResult.Text = "Число Номер Частота\n";
            txtResult.Text += "----------------\n";
            var groupsA = numbers.GroupBy(n => n);
            foreach (var group in groupsA)
            {
                txtResult.Text += $"{group.Key} - {group.Count()}\n";
            }
            //пункт b
            txtResult.Text += "Число Частота(старого массива)\n";
            txtResult.Text += "----------------\n";
            double[] newArray = numbers.Select(num => num * numbers.Count(n => n == num)).ToArray();
            var groupsB = newArray.GroupBy(n => n);
            foreach (var group in groupsB)
            {
                txtResult.Text += $"{group.Key} - {group.Count()}\n";
            }
        }

        private void btnSort_Click(object sender, RoutedEventArgs e)        //кнопка для задания 4
        {
            lblResult2.Text = string.Empty;
            string[] text = fileContent2;
            string n = txtCount.Text.Trim();
            char startChar = char.ToUpper(n[0]);
            //if (string.IsNullOrWhiteSpace(n) || startChar == ' ' || !char.IsLetter(startChar))    //проверка на входные данные
            //{
            //    lblResult2.Text = "Введите границу численности для сортировки!";
            //    return;
            //}
            //if (!long.TryParse(n, out long limit) && limit > 0)     //проверка на входные данные
            //{
            //    lblResult2.Text = "Введите границу численности в числовом формате больше 0!";
            //    return;
            //}
            //var sortedText = text.Where(line => long.Parse(line.Split(' ')[1]) > limit)
            //    .OrderBy(line => line.Split(' ')[0].Length)
            //    .ThenBy(line => line.Split(' ')[0]);

            //список стран с опр буквы  в обратном порядке не более 3 стран
            if (string.IsNullOrWhiteSpace(n) || startChar == ' ' || !char.IsLetter(startChar))    //проверка на входные данные
            {
                lblResult2.Text = "Введите букву для сортировки!";
                return;
            }
            if (n.Length > 1)    //проверка на входные данные
            {
                lblResult2.Text = "Введите одну букву для сортировки!";
                return;
            }
            var sortedText = text.Where(c => c.StartsWith(startChar.ToString())).OrderByDescending(c => c).Take(3).ToList();
            lblResult2.Text = $"Упорядоченный список стран, у которых название начинается с {startChar}:\n";
            foreach (string line in sortedText)
            {
                lblResult2.Text += line + "\n";
            }
            if (sortedText.Count == 0)
                lblResult2.Text += "список пуст";
        }
    }
}
