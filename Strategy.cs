using System;
using System.Text;

namespace Lab4
{
    public interface IEncryptionStrategy 
    { 
        void Encrypt(string data); 
    }

    public class Base64Encryption : IEncryptionStrategy
    {
        public void Encrypt(string data) => 
            Console.WriteLine($"[Base64]: {Convert.ToBase64String(Encoding.UTF8.GetBytes(data))}");
    }

    public class AesEncryption : IEncryptionStrategy
    {
        public void Encrypt(string data) => Console.WriteLine($"[AES]: Дані '{data}' захищено алгоритмом AES-256");
    }

    public class RsaEncryption : IEncryptionStrategy
    {
        public void Encrypt(string data) => Console.WriteLine($"[RSA]: Дані '{data}' зашифровано асиметричним ключем RSA");
    }

    public class EncryptionContext
    {
        private IEncryptionStrategy _strategy;
        
        public void SetStrategy(IEncryptionStrategy strategy) => _strategy = strategy;
        
        public void ExecuteEncryption(string data) => _strategy?.Encrypt(data);
    }
}