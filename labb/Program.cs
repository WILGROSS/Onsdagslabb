using labb.Models;
using labb.Services;

namespace labb
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            StudentCreator studentCreator = new StudentCreator();
            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("Välkommen till EC Utbildning!\n" +
                    "1: Registrera elev\n" +
                    "2: Visa alla elever\n" +
                    "3: Redigera elever\n" + 
                    "4: Ta bort en elev\n" + 
                    "5: Avsluta programmet");

                char userInput = Console.ReadKey().KeyChar;

                Console.Clear();
                if (userInput != null) {
                    if (userInput == '1')
                    {
                        Console.WriteLine("Skriv studentens namn:");
                        string name = Console.ReadLine();
                        Console.Clear();
                        Console.WriteLine("Skriv studentens ålder:");
                        int age = int.Parse(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Skriv studentens skola:");
                        string school = Console.ReadLine();
                        Console.Clear();

                        bool isActive = false;
                        while (true)
                        {
                            Console.WriteLine("Är studenten aktiv? (j/n):");
                            string isActiveInput = Console.ReadLine().ToLower();

                            if (isActiveInput == "j")
                            {
                                isActive = true;
                                break;
                            }
                            else if (isActiveInput == "n")
                            {
                                isActive = false;
                                break;
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Ogiltigt val, försök igen.");
                            }
                        }

                        Student newStudent = studentCreator.CreateStudent(name, age, school, isActive);
                        students.Add(newStudent);

                        Console.Clear();
                        Console.WriteLine($"{name} tillagd i studentlistan! Tryck på valfri knapp för att fortsätta...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    if (userInput == '2')
                    {
                        foreach (Student currentStudent in students)
                        {
                            if (currentStudent.IsActive == false) continue;

                            Console.WriteLine($"Namn: {currentStudent.Name}\n" +
                                $"Ålder: {currentStudent.Age}\n" +
                                $"Skola: {currentStudent.School}\n" +
                                $"Aktiv: {(currentStudent.IsActive ? "Ja" : "Nej")}\n-----------------------------\n");
                        }

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nTryck på valfri knapp för att fortsätta...");
                        Console.ReadKey();
                        Console.ResetColor();
                        Console.Clear();
                    }
                    if (userInput == '3')
                    {
                        Console.Clear();
                        for (int i = 0; i < students.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}: {students[i].Name}");
                        }
                        Console.WriteLine("Välj en elev att redigera genom att skriva numret:");
                        int studentIndex = int.Parse(Console.ReadLine()) - 1;

                        Console.Clear();

                        Console.WriteLine("Skriv studentens nya namn:");
                        string name = Console.ReadLine();
                        Console.Clear();
                        Console.WriteLine("Skriv studentens nya ålder:");
                        int age = int.Parse(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Skriv studentens nya skola:");
                        string school = Console.ReadLine();
                        Console.Clear();

                        bool isActive = false;
                        while (true)
                        {
                            Console.WriteLine("Är studenten aktiv? (j/n):");
                            string isActiveInput = Console.ReadLine().ToLower();

                            if (isActiveInput == "j")
                            {
                                isActive = true;
                                break;
                            }
                            else if (isActiveInput == "n")
                            {
                                isActive = false;
                                break;
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine("Ogiltigt val, försök igen.");
                            }
                        }

                        studentCreator.UpdateStudent(students[studentIndex], name, age, school, isActive);

                        Console.Clear();
                        Console.WriteLine($"{students[studentIndex].Name} uppdaterad i studentlistan! Tryck på valfri knapp för att fortsätta...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    if (userInput == '4')
                    {
                        Console.Clear();
                        for (int i = 0; i < students.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}: {students[i].Name}");
                        }
                        Console.WriteLine("Välj en elev att radera genom att skriva numret:");
                        int studentIndex = int.Parse(Console.ReadLine()) - 1;

                        Console.Clear();
                        Console.WriteLine($"{students[studentIndex].Name} har tagits bort från studentlistan! Tryck på valfri knapp för att fortsätta...");

                        students.RemoveAt(studentIndex);

                        Console.ReadKey();
                        Console.Clear();
                    }
                    if (userInput == '5')
                    {
                        Console.WriteLine("Avslutar programmet...");
                        Thread.Sleep(2000);
                        isRunning = false;
                    }
                }
            }
        }
    }
}
