using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Globalization;

class Student
{
    public string? FirstName { get; set; }
    public string? MiddleInitial { get; set; }
    public string? LastName { get; set; }
    public DateTime Birthdate { get; set; }
    public int Age { get; set; }
    public string? Address { get; set; }
    public string? Contact { get; set; }
    public string? Course { get; set; }
    public string? Year { get; set; }
    public List<string> Subjects { get; set; } = new();
    public List<string> Grades { get; set; } = new();
}

class Program
{
    static string file = "students.txt";

    static void Main()
    {
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine("1. Register Student");
            Console.WriteLine("2. Enroll Subjects");
            Console.WriteLine("3. Enter Grades");
            Console.WriteLine("4. Show Student Grades");
            Console.WriteLine("5. Exit");
            Console.Write("Enter choice: ");

            string input = Console.ReadLine()!;

            while (!int.TryParse(input, out choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Invalid choice. Enter 1-5 only.");
                Console.Write("Enter again: ");
                input = Console.ReadLine()!;
            }

            switch (choice)
            {
                case 1: RegisterStudent(); break;
                case 2: EnrollSubjects(); break;
                case 3: EnterGrades(); break;
                case 4: ShowGrades(); break;
                case 5: Console.WriteLine("Program Closed."); break;
            }
        }
    }

    static List<Student> LoadData()
    {
        if (!File.Exists(file))
            return new List<Student>();

        string json = File.ReadAllText(file);

        if (string.IsNullOrWhiteSpace(json))
            return new List<Student>();

        return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
    }

    static void SaveData(List<Student> list)
    {
        string json = JsonSerializer.Serialize(list,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(file, json);
    }

    static int ComputeAge(DateTime birthdate)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birthdate.Year;

        if (birthdate > today.AddYears(-age))
            age--;

        return age;
    }

    static void RegisterStudent()
    {
        List<Student> students = LoadData();
        Student s = new Student();

        Console.Write("First Name: ");
        s.FirstName = Console.ReadLine();

        Console.Write("Middle Initial: ");
        s.MiddleInitial = Console.ReadLine();

        Console.Write("Last Name: ");
        s.LastName = Console.ReadLine();

        DateTime bday;
        Console.Write("Birthdate (mm/dd/yyyy): ");
        string input = Console.ReadLine()!;

        while (!DateTime.TryParseExact(input, "MM/dd/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out bday)
            || bday > DateTime.Today)
        {
            Console.WriteLine("Invalid birthdate.");
            Console.Write("Enter again (ex: 01/23/2007): ");
            input = Console.ReadLine()!;
        }

        s.Birthdate = bday;
        s.Age = ComputeAge(bday);
        Console.WriteLine("Age: " + s.Age);

        Console.Write("Address: ");
        s.Address = Console.ReadLine();

        string contact;
        Console.Write("Contact Number: ");
        contact = Console.ReadLine()!;

        while (!long.TryParse(contact, out _))
        {
            Console.WriteLine("Invalid contact. Numbers only.");
            Console.Write("Enter again: ");
            contact = Console.ReadLine()!;
        }

        s.Contact = contact;

        Console.Write("Course: ");
        s.Course = Console.ReadLine();

        Console.Write("Year: ");
        s.Year = Console.ReadLine();

        students.Add(s);
        SaveData(students);

        Console.WriteLine("Student Registered Successfully.");
    }

    static void EnrollSubjects()
    {
        List<Student> students = LoadData();

        Console.Write("Enter Last Name: ");
        string lname = Console.ReadLine()!;

        bool found = false;

        foreach (Student s in students)
        {
            if (s.LastName == lname)
            {
                found = true;
                s.Subjects.Clear();

                for (int i = 1; i <= 9; i++)
                {
                    Console.Write("Subject " + i + ": ");
                    s.Subjects.Add(Console.ReadLine()!);
                }
                break;
            }
        }

        if (!found)
            Console.WriteLine("Student not found.");
        else
        {
            SaveData(students);
            Console.WriteLine("Subjects Enrolled.");
        }
    }

    static void EnterGrades()
    {
        List<Student> students = LoadData();

        Console.Write("Enter Last Name: ");
        string lname = Console.ReadLine()!;

        bool found = false;

        foreach (Student s in students)
        {
            if (s.LastName == lname)
            {
                found = true;
                s.Grades.Clear();

                for (int i = 1; i <= 9; i++)
                {
                    string grade;
                    Console.Write("Grade Subject " + i + ": ");
                    grade = Console.ReadLine()!;

                    while (!double.TryParse(grade, out _))
                    {
                        Console.WriteLine("Invalid grade.");
                        Console.Write("Enter again: ");
                        grade = Console.ReadLine()!;
                    }

                    s.Grades.Add(grade);
                }
                break;
            }
        }

        if (!found)
            Console.WriteLine("Student not found.");
        else
        {
            SaveData(students);
            Console.WriteLine("Grades Saved.");
        }
    }

    static void ShowGrades()
    {
        List<Student> students = LoadData();

        Console.Write("Enter Last Name: ");
        string lname = Console.ReadLine()!;

        bool found = false;

        foreach (Student s in students)
        {
            if (s.LastName == lname)
            {
                found = true;

                Console.WriteLine("\nSTUDENT INFO");
                Console.WriteLine(s.FirstName + " " + s.LastName);
                Console.WriteLine("Age: " + s.Age);
                Console.WriteLine("Course: " + s.Course);

                if (s.Grades.Count == 0)
                {
                    Console.WriteLine("No grades yet.");
                    break;
                }

                double total = 0;

                foreach (string g in s.Grades)
                    total += Convert.ToDouble(g);

                double avg = total / s.Grades.Count;

                Console.WriteLine("Overall Average: " + avg);

                if (avg >= 75)
                    Console.WriteLine("PASSED");
                else
                    Console.WriteLine("FAILED");

                break;
            }
        }

        if (!found)
            Console.WriteLine("Student not found.");
    }
}
