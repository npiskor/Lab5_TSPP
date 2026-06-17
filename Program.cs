using System;
using System.Text;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("1. FACTORY METHOD");
            
            UserFactory adminFactory = new AdminFactory();
            User admin = adminFactory.CreateUser();
            admin.GetInfo();

            UserFactory employeeFactory = new EmployeeFactory();
            User employee = employeeFactory.CreateUser();
            employee.GetInfo();
            
            Console.WriteLine();

            Console.WriteLine("2. COMPOSITE");
            
            Directory firstDir = new Directory("Папка_1");
            Directory secondDir = new Directory("Папка_2");
            
            firstDir.Add(new File("Файл_1.docx"));
            secondDir.Add(new File("Файл_2.mp3"));
            secondDir.Add(new File("Файл_3.png"));
            
            firstDir.Add(secondDir); 
            
            firstDir.Display(); 
            Console.WriteLine();

            Console.WriteLine("3. STRATEGY");
            
            EncryptionContext context = new EncryptionContext();
            string myData = "Зашифровані_дані";

            context.SetStrategy(new Base64Encryption());
            context.ExecuteEncryption(myData);

            context.SetStrategy(new AesEncryption());
            context.ExecuteEncryption(myData);

            context.SetStrategy(new RsaEncryption());
            context.ExecuteEncryption(myData);

            Console.WriteLine("\nНатисніть Enter, щоб вийти...");
            Console.ReadLine();
        }
    }
} // Коментар для зміни файлу