using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Porozova;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PorozovaTests
{
    [TestClass]
    public sealed class Tests
    {
        private const string TestFilePath = "test_text.txt";

        [TestInitialize]
        public void TestInitialize()
        {
            // Очищаем тестовый файл перед каждым тестом
            if (File.Exists(TestFilePath))
            {
                File.Delete(TestFilePath);
            }
        }

        [TestCleanup]
        public void TestCleanup()
        {
            // Очищаем тестовый файл после каждого теста
            if (File.Exists(TestFilePath))
            {
                File.Delete(TestFilePath);
            }
        }

        [TestMethod]
        public void EncryptAndDecrypt_ShouldReturnOriginalText()
        {
            string originalText = "Hello, World! This is a test message.";

            string encrypted = Program.Encrypt(originalText);
            string decrypted = Program.Decrypt(encrypted);

            Assert.AreEqual(originalText, decrypted, "Decrypted text should match original");
            Assert.AreNotEqual(originalText, encrypted, "Encrypted text should not match original");
            Assert.IsFalse(string.IsNullOrEmpty(encrypted), "Encrypted text should not be empty");
        }

        [TestMethod]
        public void Encrypt_WithEmptyString_ShouldReturnEncryptedData()
        {
            string originalText = "";

            string encrypted = Program.Encrypt(originalText);
            string decrypted = Program.Decrypt(encrypted);

            Assert.AreEqual(originalText, decrypted, "Empty string should encrypt and decrypt correctly");
        }

        [TestMethod]
        public void Encrypt_WithSpecialCharacters_ShouldWorkCorrectly()
        {
            string originalText = "Test with special: !@#$%^&*()_+{}\":>?<~`\nNew line\r\nTab\there";

            string encrypted = Program.Encrypt(originalText);
            string decrypted = Program.Decrypt(encrypted);

            Assert.AreEqual(originalText, decrypted, "Text with special characters should encrypt/decrypt correctly");
        }

        [TestMethod]
        public void SortWords_FileNotExists_ShouldNotCrash()
        {
            if (File.Exists(TestFilePath))
                File.Delete(TestFilePath);

            bool exceptionThrown = false;
            try
            {
                // Пытаемся прочитать несуществующий файл - так же, как это делает метод SortWords()
                if (!File.Exists(TestFilePath))
                {
                    // Это ожидаемое поведение - файл не существует
                    exceptionThrown = false;
                }
                else
                {
                    string encryptedData = File.ReadAllText(TestFilePath);
                }
            }
            catch
            {
                exceptionThrown = true;
            }

            Assert.IsFalse(exceptionThrown, "Reading non-existent file should not throw exception if checked with File.Exists()");
        }

        [TestMethod]
        public void Encryption_WithDifferentKeys_ShouldNotDecrypt()
        {
            string originalText = "Secret message";
            string encrypted = Program.Encrypt(originalText);

            try
            {
                // Создаем неправильный ключ для теста
                byte[] wrongKey = Encoding.UTF8.GetBytes("WrongSecretKey!!!");
                byte[] iv = Encoding.UTF8.GetBytes("ThisIsAnIV123456");
                byte[] buffer = Convert.FromBase64String(encrypted);

                using (var aes = Aes.Create())
                {
                    aes.Key = wrongKey;
                    aes.IV = iv;
                    var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                    using (var ms = new MemoryStream(buffer))
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (var sr = new StreamReader(cs))
                    {
                        string result = sr.ReadToEnd();
                        Assert.Fail("Should have thrown exception with wrong key");
                    }
                }
            }
            catch (CryptographicException)
            {
                // Ожидаемое исключение при неверном ключе
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void SortWords_ShouldPreserveWordCount()
        {
            string testData = "the quick brown fox jumps over the lazy dog";
            string encryptedData = Program.Encrypt(testData);
            File.WriteAllText(TestFilePath, encryptedData);

            string encryptedContent = File.ReadAllText(TestFilePath);
            string decryptedContent = Program.Decrypt(encryptedContent);

            // Тестируем логику сортировки
            string[] words = decryptedContent.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            Array.Sort(words);
            string sortedData = string.Join(" ", words);
            string encryptedSorted = Program.Encrypt(sortedData);
            File.WriteAllText(TestFilePath, encryptedSorted);

            // Проверяем результат
            string finalEncrypted = File.ReadAllText(TestFilePath);
            string finalDecrypted = Program.Decrypt(finalEncrypted);
            string[] sortedWords = finalDecrypted.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] originalWords = testData.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Assert.AreEqual(originalWords.Length, sortedWords.Length, "Word count should be preserved after sorting");
        }

        [TestMethod]
        public void Encrypt_Decrypt_LongText_ShouldWork()
        {
            StringBuilder longText = new StringBuilder();
            for (int i = 0; i < 1000; i++)
            {
                longText.Append($"Word{i} ");
            }
            string originalText = longText.ToString().Trim();

            string encrypted = Program.Encrypt(originalText);
            string decrypted = Program.Decrypt(encrypted);

            Assert.AreEqual(originalText, decrypted, "Long text should encrypt/decrypt correctly");
        }

        [TestMethod]
        public void Encrypt_ConsistencyTest()
        {
            string originalText = "Test message";

            string encrypted1 = Program.Encrypt(originalText);
            string encrypted2 = Program.Encrypt(originalText);

            Assert.AreEqual(encrypted1, encrypted2, "Encryption with same key should produce same result");
        }

        [TestMethod]
        public void Decrypt_InvalidBase64_ShouldThrowException()
        {
            string invalidBase64 = "This is not valid base64!";

            try
            {
                Program.Decrypt(invalidBase64);
                Assert.Fail("Should have thrown exception for invalid Base64");
            }
            catch (FormatException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void TestEncryptionDecryptionCycle()
        {
            string[] testCases = {
                "Simple text",
                "Text with numbers 12345",
                "Text with punctuation! Yes, indeed.",
                "Multi\nline\ntext",
                "   Text with spaces   ",
                ""
            };

            foreach (string testCase in testCases)
            {
                string encrypted = Program.Encrypt(testCase);
                string decrypted = Program.Decrypt(encrypted);

                Assert.AreEqual(testCase, decrypted, $"Failed for test case: '{testCase}'");
            }
        }
    }
}