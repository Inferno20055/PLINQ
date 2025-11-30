using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using static System.Console;

namespace PLINQ
{
    public class Resume
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public int Experience { get; set; }
        public string City { get; set; }
        public decimal SalaryDemand { get; set; }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            CreateFile();

            List<int> numbers = new List<int>();
            string filename = "numbers.txt"; 

            try
            {
                numbers = File.ReadLines(filename)
                              .Where(line => int.TryParse(line, out _))
                              .Select(int.Parse)
                              .ToList();
            }
            catch (FileNotFoundException)
            {
                WriteLine($"Файл '{filename}' не найден.");
                return;
            }

            int uniqueCount = numbers.AsParallel()
                                     .Distinct()
                                     .Count();

            WriteLine($"Количество уникальных значений: {uniqueCount}");

            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();
            //задание 2
            try
            {
                numbers = File.ReadLines(filename)
                              .Where(line => int.TryParse(line, out _))
                              .Select(int.Parse)
                              .ToList();
            }
            catch (Exception ex)
            {
                WriteLine($"Ошибка: {ex.Message}");
                return;
            }

            int maxLength = 1; 

            if (numbers.Count == 0)
            {
                WriteLine("Список пуст или отсутствуют данные.");
                return;
            }

            maxLength = numbers
                .AsParallel()
                .Select((value, index) => {
                    int length = 1;
                    for (int i = index + 1; i < numbers.Count; i++)
                    {
                        if (numbers[i] > numbers[i - 1])
                            length++;
                        else
                            break;
                    }
                    return length;
                })
                .Max();

            WriteLine($"Максимальная длина возрастающей последовательности: {maxLength}");
            WriteLine("Обработка завершена. Нажмите любую клавишу для выхода.");
            ReadKey();
            //задание 3
            CreateFile1();

            var files = new List<string> { "resume.txt" };

            var allResumes = new List<Resume>();
            var lockObj = new object();

            Parallel.ForEach(files, file =>
            {
                if (Directory.Exists(file))
                {
                    var allFiles = Directory.GetFiles(file, "*.txt");
                    foreach (var f in allFiles)
                    {
                        var resumes = ParseResumesFromFile(f);
                        lock (lockObj)
                        {
                            allResumes.AddRange(resumes);
                        }
                    }
                }
                else if (File.Exists(file))
                {
                    var resumes = ParseResumesFromFile(file);
                    lock (lockObj)
                    {
                        allResumes.AddRange(resumes);
                    }
                }
            });

            // Отчёты
            var mostExperienced = allResumes.OrderByDescending(r => r.Experience).FirstOrDefault();
            var leastExperienced = allResumes.OrderBy(r => r.Experience).FirstOrDefault();

            var candidatesByCity = allResumes
                .GroupBy(r => r.City)
                .ToDictionary(g => g.Key, g => g.ToList());

            var minSalaryCandidate = allResumes.OrderBy(r => r.SalaryDemand).FirstOrDefault();
            var maxSalaryCandidate = allResumes.OrderByDescending(r => r.SalaryDemand).FirstOrDefault();

            Console.WriteLine($"Самый опытный кандидат: {mostExperienced?.Name} с {mostExperienced?.Experience} лет.");
            Console.WriteLine($"Самый неопытный кандидат: {leastExperienced?.Name} с {leastExperienced?.Experience} лет.");

            foreach (var cityGroup in candidatesByCity)
            {
                Console.WriteLine($"Город: {cityGroup.Key}");
                foreach (var candidate in cityGroup.Value)
                {
                    Console.WriteLine($"  {candidate.Name}");
                }
            }

            Console.WriteLine($"Кандидат с минимальным зарплатным требованием: {minSalaryCandidate?.Name} - {minSalaryCandidate?.SalaryDemand}");
            Console.WriteLine($"Кандидат с максимальным зарплатным требованием: {maxSalaryCandidate?.Name} - {maxSalaryCandidate?.SalaryDemand}");
        }

        static List<Resume> ParseResumesFromFile(string filename)
        {
            var resumes = new List<Resume>();
            foreach (var line in File.ReadAllLines(filename))
            {
                var parts = line.Split(';');
                if (parts.Length == 5)
                {
                    var resume = new Resume
                    {
                        Name = parts[0],
                        Age = int.TryParse(parts[1], out var age) ? age : 0,
                        Experience = int.TryParse(parts[2], out var exp) ? exp : 0,
                        City = parts[3],
                        SalaryDemand = decimal.TryParse(parts[4], out var sal) ? sal : 0
                    };
                    resumes.Add(resume);
                }
            }
            return resumes;
        }
        static void CreateFile() {

            string filename = "numbers.txt";
            
            int[] numbers = { 5, 3, 7, 3, 9, 5, 2, 8, 7, 10, 1 };

            try
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    foreach (int num in numbers)
                    {
                        writer.WriteLine(num);
                    }
                }

                WriteLine($"Файл '{filename}' успешно создан и заполнен данными.");
            }
            catch (Exception ex)
            {
                WriteLine($"Ошибка при создании файла: {ex.Message}");
            }
        }
        static void CreateFile1()
        {
            string filename = "resume.txt";

            var resumes = new List<string>
            {
                "Иван Иванов;30;5;Москва;60000",
                "Петр Петров;25;2;Санкт-Петербург;45000",
                "Анна Смирнова;35;10;Москва;80000",
                "Олег Кузнецов;28;3;Казань;40000",
                "Мария Иванова;40;15;Саратов;90000",
                "Алексей Волков;22;1;Москва;35000"
            };

            try
            {
                using (StreamWriter writer = new StreamWriter(filename))
                {
                    foreach (var line in resumes)
                    {
                        writer.WriteLine(line);
                    }
                }
                Console.WriteLine($"Файл '{filename}' успешно создан и заполнен тестовыми резюме.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании файла: {ex.Message}");
            }
        }
    }
}
