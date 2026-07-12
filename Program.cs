using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeApp
{
    class Program
    {
        static List<Employee> employees = new List<Employee>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;


            employees.Add(new Employee("Якутенко Артем Володимирович", "Розробник", 45000, "artem@company.com"));
            employees.Add(new Employee("Іванов Дмитро Андрійович", "Тестувальник", 30000, "dmitro@company.com"));
            employees.Add(new Employee("Сидоров Олег Миколайович", "Дизайнер", 35000, "oleg@company.com"));

            while (true)
            {
                Console.WriteLine("\n--- Облік співробітників ---");
                Console.WriteLine("1. Показати всіх співробітників");
                Console.WriteLine("2. Додати співробітника");
                Console.WriteLine("3. Видалити співробітника (за ПІБ)");
                Console.WriteLine("4. Змінити інформацію про співробітника");
                Console.WriteLine("5. Пошук співробітників");
                Console.WriteLine("6. Сортування співробітників");
                Console.WriteLine("0. Вихід");
                Console.Write("Виберіть дію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllEmployees();
                        break;
                    case "2":
                        AddEmployee();
                        break;
                    case "3":
                        DeleteEmployee();
                        break;
                    case "4":
                        UpdateEmployee();
                        break;
                    case "5":
                        SearchEmployees();
                        break;
                    case "6":
                        SortEmployees();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неправильний вибір, спробуйте ще раз.");
                        break;
                }
            }
        }

        static void ShowAllEmployees()
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }
            Console.WriteLine("\nСписок співробітників:");
            foreach (var emp in employees)
            {
                emp.ShowInfo();
            }
        }

        static void AddEmployee()
        {
            Console.Write("Введіть ПІБ: ");
            string name = Console.ReadLine();
            Console.Write("Введіть посаду: ");
            string pos = Console.ReadLine();
            Console.Write("Введіть зарплату: ");
            decimal salary = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Введіть робочий email: ");
            string email = Console.ReadLine();

            employees.Add(new Employee(name, pos, salary, email));
            Console.WriteLine("Співробітника успішно додано!");
        }

        static void DeleteEmployee()
        {
            Console.Write("Введіть ПІБ співробітника, якого треба видалити: ");
            string name = Console.ReadLine();

            Employee empToDelete = employees.Find(e => e.FullName.ToLower() == name.ToLower());

            if (empToDelete != null)
            {
                employees.Remove(empToDelete);
                Console.WriteLine("Співробітника видалено.");
            }
            else
            {
                Console.WriteLine("Співробітника з таким ПІБ не знайдено.");
            }
        }

        static void UpdateEmployee()
        {
            Console.Write("Введіть ПІБ співробітника, дані якого треба змінити: ");
            string name = Console.ReadLine();

            Employee emp = employees.Find(e => e.FullName.ToLower() == name.ToLower());

            if (emp != null)
            {
                Console.Write("Введіть нову посаду (або натисніть Enter, щоб залишити поточну): ");
                string newPos = Console.ReadLine();
                if (!string.IsNullOrEmpty(newPos)) emp.Position = newPos;

                Console.Write("Введіть нову зарплату (або натисніть Enter, щоб залишити поточну): ");
                string newSalaryStr = Console.ReadLine();
                if (!string.IsNullOrEmpty(newSalaryStr)) emp.Salary = Convert.ToDecimal(newSalaryStr);

                Console.Write("Введіть новий email (або натисніть Enter, щоб залишити поточний): ");
                string newEmail = Console.ReadLine();
                if (!string.IsNullOrEmpty(newEmail)) emp.WorkEmail = newEmail;

                Console.WriteLine("Дані успішно оновлено!");
            }
            else
            {
                Console.WriteLine("Співробітника не знайдено.");
            }
        }

        static void SearchEmployees()
        {
            Console.WriteLine("Шукати за: 1 - ПІБ, 2 - Посада");
            string choice = Console.ReadLine();
            Console.Write("Введіть текст для пошуку: ");
            string keyword = Console.ReadLine().ToLower();

            List<Employee> results = new List<Employee>();

            if (choice == "1")
            {
                results = employees.Where(e => e.FullName.ToLower().Contains(keyword)).ToList();
            }
            else if (choice == "2")
            {
                results = employees.Where(e => e.Position.ToLower().Contains(keyword)).ToList();
            }

            Console.WriteLine("\nРезультати пошуку:");
            if (results.Count == 0) Console.WriteLine("Нічого не знайдено.");
            foreach (var emp in results) emp.ShowInfo();
        }

        static void SortEmployees()
        {
            Console.WriteLine("Сортувати за: 1 - ПІБ, 2 - Зарплата");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                employees = employees.OrderBy(e => e.FullName).ToList();
                Console.WriteLine("Відсортовано за ПІБ.");
            }
            else if (choice == "2")
            {
                employees = employees.OrderByDescending(e => e.Salary).ToList();
                Console.WriteLine("Відсортовано за зарплатою.");
            }
            else
            {
                Console.WriteLine("Неправильний вибір.");
            }
        }
    }
}