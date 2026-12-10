using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static Dictionary<string, string> students = new Dictionary<string, string>();
    static Dictionary<string, string> teachers = new Dictionary<string, string>();

    static Dictionary<string, Dictionary<string, List<int>>> grades =
        new Dictionary<string, Dictionary<string, List<int>>>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;

        LoadSampleData();

        while (true)
        {
            Console.WriteLine("\n=== УПРАВЛЕНИЕ НА УЧИЛИЩЕ ===");
            Console.WriteLine("1. Покажи ученици");
            Console.WriteLine("2. Добави ученик");
            Console.WriteLine("3. Покажи учители");
            Console.WriteLine("4. Добави учител");
            Console.WriteLine("5. Въведи оценка");
            Console.WriteLine("6. Покажи оценки на ученик");
            Console.WriteLine("--- Справки (Част 2) ---");
            Console.WriteLine("7. Среден успех на ученик");
            Console.WriteLine("8. Среден успех по предмет");
            Console.WriteLine("9. Най-добър ученик");
            Console.WriteLine("10. Всички оценки по предмет");
            Console.WriteLine("11. Ученици със слаб 2 по поне един предмет");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowStudents(); break;
                case "2": AddStudent(); break;
                case "3": ShowTeachers(); break;
                case "4": AddTeacher(); break;
                case "5": AddGrade(); break;
                case "6": ShowGrades(); break;
                case "7": ShowStudentAverage(); break;
                case "8": ShowSubjectAverage(); break;
                case "9": ShowBestStudent(); break;
                case "10": ShowAllGradesBySubject(); break;
                case "11": ShowStudentsWithFailGrade(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор!"); break;
            }
        }
    }

    static void LoadSampleData()
    {
        students.Add("Иван Петров", "10А");
        students.Add("Мария Георгиева", "10А");
        students.Add("Георги Димитров", "10Б");
        students.Add("Елена Иванова", "10Б");
        students.Add("Николай Стоянов", "10В");

        teachers.Add("Петър Иванов", "Математика");
        teachers.Add("Мария Петрова", "Български език");
        teachers.Add("Георги Николов", "История");
        teachers.Add("Анна Димова", "Информатика");
        teachers.Add("Иван Георгиев", "Английски език");

        grades["Иван Петров"] = new Dictionary<string, List<int>>();
        grades["Иван Петров"]["Математика"] = new List<int> { 5, 6 };

        grades["Мария Георгиева"] = new Dictionary<string, List<int>>();
        grades["Мария Георгиева"]["Български език"] = new List<int> { 6, 5 };

        grades["Георги Димитров"] = new Dictionary<string, List<int>>();
        grades["Георги Димитров"]["История"] = new List<int> { 4, 5, 2 };
    }

    static void ShowStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("Няма ученици.");
            return;
        }

        foreach (var student in students)
            Console.WriteLine(student.Key + " - " + student.Value);
    }

    static void AddStudent()
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || students.ContainsKey(name))
        {
            Console.WriteLine("Невалидно име или ученикът вече съществува.");
            return;
        }

        Console.Write("Клас: ");
        string studentClass = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(studentClass))
        {
            Console.WriteLine("Невалиден клас.");
            return;
        }

        students.Add(name, studentClass);
        Console.WriteLine("Ученикът е добавен.");
    }

    static void ShowTeachers()
    {
        if (teachers.Count == 0)
        {
            Console.WriteLine("Няма учители.");
            return;
        }

        foreach (var teacher in teachers)
            Console.WriteLine(teacher.Key + " - " + teacher.Value);
    }

    static void AddTeacher()
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || teachers.ContainsKey(name))
        {
            Console.WriteLine("Невалидно име или учителят вече съществува.");
            return;
        }

        Console.Write("Предмет: ");
        string subject = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(subject))
        {
            Console.WriteLine("Невалиден предмет.");
            return;
        }

        teachers.Add(name, subject);
        Console.WriteLine("Учителят е добавен.");
    }

    static void AddGrade()
    {
        Console.Write("Име на ученик: ");
        string name = Console.ReadLine();

        if (!students.ContainsKey(name))
        {
            Console.WriteLine("Няма такъв ученик.");
            return;
        }

        Console.Write("Предмет: ");
        string subject = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(subject))
        {
            Console.WriteLine("Невалиден предмет.");
            return;
        }

        Console.Write("Оценка (2-6): ");

        if (!int.TryParse(Console.ReadLine(), out int grade) ||
            grade < 2 || grade > 6)
        {
            Console.WriteLine("Невалидна оценка.");
            return;
        }

        if (!grades.ContainsKey(name))
            grades[name] = new Dictionary<string, List<int>>();

        if (!grades[name].ContainsKey(subject))
            grades[name][subject] = new List<int>();

        grades[name][subject].Add(grade);

        Console.WriteLine("Оценката е добавена.");
    }

    static void ShowGrades()
    {
        Console.Write("Име на ученик: ");
        string name = Console.ReadLine();

        if (!students.ContainsKey(name))
        {
            Console.WriteLine("Няма такъв ученик.");
            return;
        }

        if (!grades.ContainsKey(name) || grades[name].Count == 0)
        {
            Console.WriteLine("Ученикът няма оценки.");
            return;
        }

        Console.WriteLine("Оценки на " + name + ":");

        foreach (var subject in grades[name])
        {
            Console.Write(subject.Key + ": ");

            foreach (int grade in subject.Value)
                Console.Write(grade + " ");

            Console.WriteLine();
        }
    }

    // ==================== ЧАСТ 2: СПРАВКИ ====================

    // 7. Среден успех на ученик
    static void ShowStudentAverage()
    {
        Console.Write("Име на ученик: ");
        string name = Console.ReadLine();

        if (!students.ContainsKey(name))
        {
            Console.WriteLine("Няма такъв ученик.");
            return;
        }

        if (!grades.ContainsKey(name) || grades[name].Count == 0)
        {
            Console.WriteLine("Ученикът няма оценки.");
            return;
        }

        int sum = 0;
        int count = 0;

        foreach (var subject in grades[name])
        {
            foreach (int grade in subject.Value)
            {
                sum += grade;
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Ученикът няма оценки.");
            return;
        }

        double avg = (double)sum / count;
        Console.WriteLine($"Среден успех на {name}: {avg:F2}");
    }

    // 8. Среден успех по предмет
    static void ShowSubjectAverage()
    {
        Console.Write("Предмет: ");
        string subject = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(subject))
        {
            Console.WriteLine("Невалиден предмет.");
            return;
        }

        int sum = 0;
        int count = 0;

        foreach (var studentGrades in grades.Values)
        {
            if (studentGrades.ContainsKey(subject))
            {
                foreach (int grade in studentGrades[subject])
                {
                    sum += grade;
                    count++;
                }
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Няма оценки по този предмет.");
            return;
        }

        double avg = (double)sum / count;
        Console.WriteLine($"Среден успех по {subject}: {avg:F2}");
    }

    // 9. Най-добър ученик
    static void ShowBestStudent()
    {
        string bestStudent = null;
        double bestAvg = -1;

        foreach (var entry in grades)
        {
            int sum = 0;
            int count = 0;

            foreach (var subjectGrades in entry.Value.Values)
            {
                foreach (int grade in subjectGrades)
                {
                    sum += grade;
                    count++;
                }
            }

            if (count > 0)
            {
                double avg = (double)sum / count;
                if (avg > bestAvg)
                {
                    bestAvg = avg;
                    bestStudent = entry.Key;
                }
            }
        }

        if (bestStudent == null)
        {
            Console.WriteLine("Няма ученици с оценки.");
            return;
        }

        Console.WriteLine($"Най-добър ученик: {bestStudent} (среден успех: {bestAvg:F2})");
    }

    // 10. Всички оценки по даден предмет
    static void ShowAllGradesBySubject()
    {
        Console.Write("Предмет: ");
        string subject = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(subject))
        {
            Console.WriteLine("Невалиден предмет.");
            return;
        }

        bool found = false;
        Console.WriteLine($"Всички оценки по {subject}:");

        foreach (var entry in grades)
        {
            if (entry.Value.ContainsKey(subject) && entry.Value[subject].Count > 0)
            {
                Console.Write(entry.Key + ": ");
                foreach (int grade in entry.Value[subject])
                    Console.Write(grade + " ");
                Console.WriteLine();
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("Няма въведени оценки по този предмет.");
    }

    // 11. Ученици със слаб 2 по поне един предмет
    static void ShowStudentsWithFailGrade()
    {
        bool foundAny = false;
        Console.WriteLine("Ученици със слаб (2) по поне един предмет:");

        foreach (var entry in grades)
        {
            bool hasTwo = false;

            foreach (var subjectGrades in entry.Value.Values)
            {
                if (subjectGrades.Contains(2))
                {
                    hasTwo = true;
                    break;
                }
            }

            if (hasTwo)
            {
                Console.WriteLine("- " + entry.Key);
                foundAny = true;
            }
        }

        if (!foundAny)
            Console.WriteLine("Няма ученици със слаб 2.");
    }
}
