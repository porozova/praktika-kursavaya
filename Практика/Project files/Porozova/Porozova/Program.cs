using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace Porozova
{
    public class Program
    {
        // Путь к файлу для хранения данных
        static string filePath = "text.txt";

        // Точка входа в программу
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.Clear();
                // Отображение главного меню
                Console.WriteLine("Контекстное меню:");
                Console.WriteLine("1. Внести данные");
                Console.WriteLine("2. Редактировать файл");
                Console.WriteLine("3. Сортировка слов по алфавиту");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();

                // Обработка выбора пользователя
                switch (choice)
                {
                    case "1":
                        EnterData();
                        break;
                    case "2":
                        EditFile();
                        break;
                    case "3":
                        SortWords();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите Enter для продолжения.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        // Метод для ввода и сохранения данных
        public static void EnterData()
        {
            Console.WriteLine("Введите данные (завершите ввод пустой строкой):");
            StringBuilder sb = new StringBuilder();
            string line;

            // Чтение многострочного ввода до пустой строки
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                sb.AppendLine(line);
            }

            string data = sb.ToString().Trim();
            // Шифрование данных перед сохранением
            string encryptedData = Encrypt(data);
            File.WriteAllText(filePath, encryptedData);
            Console.WriteLine("Данные внесены и зашифрованы в файл.");
            Console.ReadLine();
        }

        // Метод для редактирования существующего файла
        public static void EditFile()
        {
            // Проверка существования файла
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не существует.");
                Console.ReadLine();
                return;
            }

            // Чтение и расшифровка текущих данных
            string encryptedData = File.ReadAllText(filePath);
            string decryptedData = Decrypt(encryptedData);

            // Отображение текущих данных
            Console.WriteLine("Текущие данные:");
            Console.WriteLine(decryptedData);

            Console.WriteLine("Введите новые данные (завершите ввод пустой строкой):");
            StringBuilder sb = new StringBuilder();
            string line;

            // Чтение новых данных
            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                sb.AppendLine(line);
            }

            string newData = sb.ToString().Trim();
            // Шифрование и сохранение новых данных
            string newEncryptedData = Encrypt(newData);
            File.WriteAllText(filePath, newEncryptedData);
            Console.WriteLine("Файл отредактирован и зашифрован.");
            Console.ReadLine();
        }

        // Метод для сортировки слов в файле по алфавиту
        public static void SortWords()
        {
            // Проверка существования файла
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не существует.");
                Console.ReadLine();
                return;
            }

            // Чтение и расшифровка данных
            string encryptedData = File.ReadAllText(filePath);
            string decryptedData = Decrypt(encryptedData);

            // Разделение текста на слова (игнорируя пробелы, переводы строк и табуляции)
            string[] words = decryptedData.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            // Сортировка массива слов
            Array.Sort(words);
            string sortedData = string.Join(" ", words);

            // Вывод результата сортировки
            Console.WriteLine("Отсортированные слова:");
            Console.WriteLine(sortedData);

            // Шифрование и сохранение отсортированных данных
            string encryptedSorted = Encrypt(sortedData);
            File.WriteAllText(filePath, encryptedSorted);
            Console.WriteLine("Отсортированные данные сохранены в файл.");
            Console.ReadLine();
        }

        // Метод для шифрования текста с использованием AES алгоритма
        public static string Encrypt(string plainText)
        {
            // Ключ шифрования (16 байт для AES-128)
            byte[] key = Encoding.UTF8.GetBytes("ThisIsASecretKey");
            // Вектор инициализации (16 байт)
            byte[] iv = Encoding.UTF8.GetBytes("ThisIsAnIV123456");

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Создание шифратора
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                        // Возврат зашифрованных данных в формате Base64
                        return Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
        }

        // Метод для расшифровки текста
        public static string Decrypt(string cipherText)
        {
            byte[] key = Encoding.UTF8.GetBytes("ThisIsASecretKey");
            byte[] iv = Encoding.UTF8.GetBytes("ThisIsAnIV123456");

            // Преобразование Base64 строки в массив байт
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Создание дешифратора
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream ms = new MemoryStream(buffer))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            // Чтение расшифрованного текста
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}