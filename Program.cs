using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudentJsonApp
{
    // Group class
    public class Group
    {
        public string Name { get; set; }
    }

    // Student class
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Group Group { get; set; }
    }

    // StudentService class
    public class StudentService
    {
        // Write (overwrite)
        public static void WriteStudentsToFile(string path, List<Student> students)
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            using (StreamWriter sw = new StreamWriter(path, false))
            {
                sw.Write(json);
            }
        }

        // Add student
        public static void AddStudentToFile(string path, Student student)
        {
            List<Student> students = new List<Student>();

            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string json = sr.ReadToEnd();

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        students = JsonSerializer.Deserialize<List<Student>>(json);
                    }
                }
            }

            students.Add(student);

            string newJson = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            using (StreamWriter sw = new StreamWriter(path, false))
            {
                sw.Write(newJson);
            }
        }

        // Remove student
        public static void RemoveStudentFromFile(string path, string studentName)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Fayl mövcud deyil.");
                return;
            }

            List<Student> students;

            using (StreamReader sr = new StreamReader(path))
            {
                string json = sr.ReadToEnd();
                students = JsonSerializer.Deserialize<List<Student>>(json);
            }

            var studentToRemove = students.Find(s => s.Name == studentName);

            if (studentToRemove == null)
            {
                Console.WriteLine("Tələbə tapılmadı.");
                return;
            }

            students.Remove(studentToRemove);

            string newJson = JsonSerializer.Serialize(students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            using (StreamWriter sw = new StreamWriter(path, false))
            {
                sw.Write(newJson);
            }
        }
    }

    // Program
    class Program
    {
        static void Main()
        {
            string path = "students.json";

            Group group = new Group { Name = "P414" };

            Student s1 = new Student { Name = "Ali", Age = 20, Group = group };
            Student s2 = new Student { Name = "Veli", Age = 22, Group = group };

            // Write
            StudentService.WriteStudentsToFile(path, new List<Student> { s1, s2 });

            // Add
            StudentService.AddStudentToFile(path, new Student
            {
                Name = "Aysel",
                Age = 21,
                Group = group
            });

            // Remove
            StudentService.RemoveStudentFromFile(path, "Ali");
        }
    }
}