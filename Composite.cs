using System;
using System.Collections.Generic;

namespace Lab4
{
    public interface IFileComponent 
    { 
        void Display(); 
    }

    public class File : IFileComponent
    {
        private string _name;
        public File(string name) { _name = name; }
        public void Display() => Console.WriteLine($"  Файл: {_name}");
    }

    public class Directory : IFileComponent
    {
        private string _name;
        private List<IFileComponent> _components = new List<IFileComponent>();

        public Directory(string name) { _name = name; }
        
        public void Add(IFileComponent component) => _components.Add(component);

        public void Display()
        {
            Console.WriteLine($"Папка: {_name}");
            foreach (var component in _components) 
            {
                component.Display();
            }
        }
    }
}