using System;
class Program
{
    static string[] names = new string[100];
    static int[] ages = new int[100];
    static double[] weights = new double[100];
    static double[] heights = new double[100];
    static double[] bmis = new double[100];
    static int memberCount = 0;

    static void Main()
    {
        
        int choice;
        do
        {
            Console.Clear();
            Console.WriteLine("1.Add Member");
            Console.WriteLine("2.View Members");
            Console.WriteLine("3.Search Member");
            Console.WriteLine("4.Calculate BMI");
            Console.WriteLine("5.Exit");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: AddMember(); break;
                case 2: ViewMembers(); break;
                case 3: SearchMember(); break;
                case 4: CalculateBMI(); break;
            }

            Console.WriteLine("Press any key...");
            Console.ReadKey();
        } while (choice != 5);
    }

    static void AddMember()
    {
        if (memberCount >= 100) { Console.WriteLine("Gym Full"); return; }

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Weight: ");
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Height: ");
        double height = Convert.ToDouble(Console.ReadLine());

        double bmi = weight / ((height / 100) * (height / 100));

        names[memberCount] = name;
        ages[memberCount] = age;
        weights[memberCount] = weight;
        heights[memberCount] = height;
        bmis[memberCount] = bmi;

        memberCount++;
        Console.WriteLine("Member Added");
    }

    static void ViewMembers()
    {
        if (memberCount == 0) { Console.WriteLine("No Members Found"); return; }

        for (int i = 0; i < memberCount; i++)
        {
            Console.WriteLine($"Name: {names[i]}");
            Console.WriteLine($"BMI: {bmis[i]:F1}");
            Console.WriteLine("----------------");
        }
    }

    static void SearchMember()
    {
        Console.Write("Name: ");
        string search = Console.ReadLine();
        bool found = false;

        for (int i = 0; i < memberCount; i++)
        {
            if (names[i].ToLower() == search.ToLower())
            {
                Console.WriteLine($"Found: {names[i]}");
                found = true;
                break;
            }
        }

        if (!found) Console.WriteLine("Member Not Found");
    }

    static void CalculateBMI()
    {
        Console.Write("Weight: ");
        double w = Convert.ToDouble(Console.ReadLine());
        Console.Write("Height: ");
        double h = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"BMI = {(w / ((h/100) * (h/100))):F1}");
    }
}