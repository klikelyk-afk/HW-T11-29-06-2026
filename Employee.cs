using System;

namespace EmployeeApp
{
    public class Employee
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public string WorkEmail { get; set; }

        public Employee(string fullName, string position, decimal salary, string workEmail)
        {
            FullName = fullName;
            Position = position;
            Salary = salary;
            WorkEmail = workEmail;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"ПІБ: {FullName} | Посада: {Position} | Зарплата: {Salary} грн | Email: {WorkEmail}");
        }
    }
}