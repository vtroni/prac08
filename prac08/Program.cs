class Program
{
    struct Employee
    {
        public string lastname;
        public string position;
        public int yearofemployment;
        public string getInfo()
        {
            return "Прізвище: " + lastname + ", Посада: " + position + ", Рік прийняття: " + yearofemployment;
        }
    }
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        List<Employee> employees = new List<Employee>();
        Employee emp;

        // 1 - Введення даних про працівників
        Console.Write("Введіть кількість працівників: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть дані працівника {i + 1}:");
            Console.Write("Прізвище: ");
            emp.lastname = Console.ReadLine();
            Console.Write("Посада: ");
            emp.position = Console.ReadLine();
            Console.Write("Рік прийняття: ");
            emp.yearofemployment = int.Parse(Console.ReadLine());
            employees.Add(emp);
        }
        // 2 - Виведення список працівників
        Console.WriteLine("\nСписок працівників:");
        foreach (var e in employees) { Console.WriteLine(e.getInfo()); }
        // 3 - Пошук кількості працівників на певній посаді
        Console.Write("\nВведвть назву посади: ");
        string searchPosition = Console.ReadLine();
        int count = 0;
        foreach (var e in employees)
        {
            if (e.position == searchPosition) { count++; }
        }
        Console.WriteLine($"Кількість працівників на посаді {searchPosition}: {count}");
        //4 - Пошук працівників, які працюють у фірмі більше 3 років
        Console.WriteLine("\nПрацівники, які працюють більше 3 років:");
        bool found = false;
        Console.Write("Введіть поточний рік: ");
        int currentYear = int.Parse(Console.ReadLine());
        foreach (var e in employees)
        {
            int experience = currentYear - e.yearofemployment;
            if (experience > 3)
            {
                Console.WriteLine($"Прізвище: {e.lastname}, Посада: {e.position}, Стаж: {experience} років");
                found = true;
            }
        }
        if (!found) { Console.WriteLine("Таких працівників немає"); }
    }
}