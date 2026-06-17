using System;

namespace Lab4
{
    public abstract class User 
    { 
        public abstract void GetInfo(); 
    }
    
    public class Admin : User { public override void GetInfo() => Console.WriteLine("Роль: Адміністратор системи"); }
    public class Manager : User { public override void GetInfo() => Console.WriteLine("Роль: Менеджер"); }
    public class Employee : User { public override void GetInfo() => Console.WriteLine("Роль: Звичайний працівник"); }

    public abstract class UserFactory 
    { 
        public abstract User CreateUser(); 
    }
    
    public class AdminFactory : UserFactory { public override User CreateUser() => new Admin(); }
    public class ManagerFactory : UserFactory { public override User CreateUser() => new Manager(); }
    public class EmployeeFactory : UserFactory { public override User CreateUser() => new Employee(); }
}