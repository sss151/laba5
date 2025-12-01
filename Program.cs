using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace laba5
{
    // Делегат для обработки ошибок
    public delegate void ErrorEventHandler(string message);

    public interface IStudentInfo
    {
        string LastName { get; set; }
        string FirstName { get; set; }
        void DisplayBasicInfo();
    }

    public interface IAcademicPerformance
    {
        List<int> Grades { get; set; }
        double AverageGrade { get; }
        int TwosCount { get; }
        void AddGrade(int grade);
        void CalculateStatistics();
    }

    public interface IFileOperations
    {
        string ToFileString();
        void FromFileString(string fileString);
    }

    // Классы для хранения данных 
    public class Institute
    {
        public string Name { get; set; }
        public List<Course> Courses { get; set; }
        public List<Student> Students { get; set; }

        public Institute()
        {
            Courses = new List<Course>();
            Students = new List<Student>();
        }
    }

    public class Course
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; }

        public Course()
        {
            Groups = new List<Group>();
        }
    }

    public class Group
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; }

        public Group()
        {
            Students = new List<Student>();
        }
    }

    public class Student : IStudentInfo, IAcademicPerformance, IFileOperations
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public List<int> Grades { get; set; }

        public Student()
        {
            Grades = new List<int>();
        }

        public double AverageGrade => Grades.Count > 0 ? Grades.Average() : 0;
        public int TwosCount => Grades.Count(g => g == 2);

        // IStudentInfo
        public void DisplayBasicInfo()
        {
            Console.WriteLine($"Студент: {LastName} {FirstName}");
        }

        // IAcademicPerformance
        public void AddGrade(int grade)
        {
            if (grade >= 2 && grade <= 5)
            {
                Grades.Add(grade);
            }
        }

        public void CalculateStatistics()
        {
            Console.WriteLine($"Средний балл: {AverageGrade:F2}");
            Console.WriteLine($"Количество двоек: {TwosCount}");
            Console.WriteLine($"Всего оценок: {Grades.Count}");
        }

        // IFileOperations
        public string ToFileString()
        {
            string grades = string.Join(",", Grades);
            return $"{LastName};{FirstName};{grades}";
        }

        public void FromFileString(string fileString)
        {
            string[] parts = fileString.Split(';');
            if (parts.Length >= 3)
            {
                LastName = parts[0];
                FirstName = parts[1];

                Grades.Clear();
                string[] gradeStrings = parts[2].Split(',');
                foreach (string gradeStr in gradeStrings)
                {
                    if (int.TryParse(gradeStr, out int grade))
                    {
                        Grades.Add(grade);
                    }
                }
            }
        }
    }

    // Класс для обработки ошибок 
    class ErrorHandler
    {
        public event ErrorEventHandler OnError;

        public void RunAllTests()
        {
            Console.WriteLine("Тестирование всех исключений");

            try { TestStackOverflow(); }
            catch (StackOverflowException ex) { OnError?.Invoke("StackOverflowException: " + ex.Message); }

            try { TestArrayTypeMismatch(); }
            catch (ArrayTypeMismatchException ex) { OnError?.Invoke("ArrayTypeMismatchException: " + ex.Message); }

            try { TestDivideByZero(); }
            catch (DivideByZeroException ex) { OnError?.Invoke("DivideByZeroException: " + ex.Message); }

            try { TestIndexOutOfRange(); }
            catch (IndexOutOfRangeException ex) { OnError?.Invoke("IndexOutOfRangeException: " + ex.Message); }

            try { TestInvalidCast(); }
            catch (InvalidCastException ex) { OnError?.Invoke("InvalidCastException: " + ex.Message); }

            try { TestOutOfMemory(); }
            catch (OutOfMemoryException ex) { OnError?.Invoke("OutOfMemoryException: " + ex.Message); }

            try { TestOverflow(); }
            catch (OverflowException ex) { OnError?.Invoke("OverflowException: " + ex.Message); }
        }

        void TestStackOverflow()
        {
            throw new StackOverflowException("Переполнение стека при глубокой рекурсии");
        }

        void TestArrayTypeMismatch()
        {
            object[] array = new string[5];
            array[0] = 123; // ArrayTypeMismatchException
        }

        void TestDivideByZero()
        {
            int a = 10;
            int b = 0;
            int c = a / b; // DivideByZeroException
        }

        void TestIndexOutOfRange()
        {
            int[] arr = new int[3];
            int y = arr[10]; // IndexOutOfRangeException
        }

        void TestInvalidCast()
        {
            object obj = "text";
            int num = (int)obj; // InvalidCastException
        }

        void TestOutOfMemory()
        {
            throw new OutOfMemoryException("Недостаточно памяти для выделения большого массива");
        }

        void TestOverflow()
        {
            checked
            {
                int max = int.MaxValue;
                int overflow = max + 1; // OverflowException
            }
        }
    }

    class Program
    {
        private static List<Institute> institutes = new List<Institute>();
        private static List<Student> allStudents = new List<Student>();

        // 3. Делегат
        public delegate void StudentDelegate(Student student);

        // Обработчик ошибок (ЛР5)
        static ErrorHandler errorHandler = new ErrorHandler();

        static void Main(string[] args)
        {
            // Подписываемся на события ошибок
            errorHandler.OnError += ShowError;

            LoadDataFromFile("students.txt");

            while (true)
            {
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СТУДЕНТАМИ ===");
                Console.WriteLine("1. Вывести всех студентов");
                Console.WriteLine("2. Найти студентов с 2+ двойками и удалить их");
                Console.WriteLine("3. Добавить нового студента");
                Console.WriteLine("4. Показать институты и курсы");
                Console.WriteLine("5. Протестировать многоадресный делегат");
                Console.WriteLine("6. Сохранить данные в файл");
                Console.WriteLine("7. Тест исключений");
                Console.WriteLine("8. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllStudents();
                        break;
                    case "2":
                        FindAndRemoveStudentsWithTwoOrMoreTwos();
                        break;
                    case "3":
                        AddNewStudent();
                        break;
                    case "4":
                        DisplayInstitutesAndCourses();
                        break;
                    case "5":
                        TestDelegate();
                        break;
                    case "6":
                        SaveDataToFile("students.txt");
                        break;
                    case "7":
                        errorHandler.RunAllTests();
                        break;
                    case "8":
                        SaveDataToFile("students.txt");
                        Console.WriteLine("Данные сохранены. Выход из программы.");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        // Метод для отображения ошибок
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ОШИБКА: {message}");
            Console.ResetColor();
        }

        // 4. Тест: делегат
        static void TestDelegate()
        {
            if (allStudents.Count == 0)
            {
                Console.WriteLine("Нет студентов для тестирования делегата.");
                return;
            }

            Console.WriteLine("=== ТЕСТИРОВАНИЕ МНОГОАДРЕСНОГО ДЕЛЕГАТА ===");

            StudentDelegate studentDelegate = DisplayStudentInfo;
            studentDelegate += DisplayStudentAcademicInfo;

            Student testStudent = allStudents[0];
            Console.WriteLine($"Тестируем делегат для студента: {testStudent.LastName} {testStudent.FirstName}");
            Console.WriteLine("--------------------------------------------------");

            studentDelegate(testStudent);

            studentDelegate -= DisplayStudentAcademicInfo;
            Console.WriteLine("\nПосле удаления метода:");
            Console.WriteLine("--------------------------------------------------");
            studentDelegate(testStudent);
        }

        // Методы для делегата
        static void DisplayStudentInfo(Student student)
        {
            Console.WriteLine("1. Базовая информация:");
            student.DisplayBasicInfo();
            Console.WriteLine();
        }

        static void DisplayStudentAcademicInfo(Student student)
        {
            Console.WriteLine("2. Академическая успеваемость:");
            student.CalculateStatistics();
            Console.WriteLine();
        }

        // Загрузка данных из файла
        static void LoadDataFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Файл {filename} не найден. Будет создан новый файл при сохранении.");
                return;
            }

            try
            {
                institutes.Clear();
                allStudents.Clear();

                using (StreamReader sr = new StreamReader(filename))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(';');
                        if (parts.Length >= 6)
                        {
                            string lastName = parts[0];
                            string firstName = parts[1];
                            string instituteName = parts[2];
                            int courseNumber = int.Parse(parts[3]);
                            string groupName = parts[4];

                            // Создаем студента
                            Student student = new Student
                            {
                                LastName = lastName,
                                FirstName = firstName
                            };

                            // Обработка оценок
                            string[] gradeStrings = parts[5].Split(',');
                            foreach (string gradeStr in gradeStrings)
                            {
                                if (int.TryParse(gradeStr, out int grade))
                                {
                                    student.Grades.Add(grade);
                                }
                            }

                            // Находим или создаем институт
                            var institute = institutes.FirstOrDefault(i => i.Name == instituteName);
                            if (institute == null)
                            {
                                institute = new Institute { Name = instituteName };
                                institutes.Add(institute);
                            }

                            // Находим или создаем курс
                            var course = institute.Courses.FirstOrDefault(c => c.Number == courseNumber);
                            if (course == null)
                            {
                                course = new Course { Number = courseNumber };
                                institute.Courses.Add(course);
                            }

                            // Находим или создаем группу
                            var group = course.Groups.FirstOrDefault(g => g.Name == groupName);
                            if (group == null)
                            {
                                group = new Group { Name = groupName };
                                course.Groups.Add(group);
                            }

                            // Добавляем студента в группу, институт и общий список
                            group.Students.Add(student);
                            institute.Students.Add(student);
                            allStudents.Add(student);
                        }
                    }
                }
                Console.WriteLine($"Данные загружены из файла {filename}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при загрузке файла: {ex.Message}");
            }
        }

        // Сохранение данных в файл
        static void SaveDataToFile(string filename)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filename, false, System.Text.Encoding.UTF8))
                {
                    foreach (var institute in institutes)
                    {
                        foreach (var course in institute.Courses)
                        {
                            foreach (var group in course.Groups)
                            {
                                foreach (var student in group.Students)
                                {
                                    string grades = string.Join(",", student.Grades);
                                    // Находим институт, курс и группу студента
                                    var studentInstitute = institutes.First(i => i.Students.Contains(student));
                                    var studentCourse = studentInstitute.Courses.First(c => c.Groups.Any(g => g.Students.Contains(student)));
                                    var studentGroup = studentCourse.Groups.First(g => g.Students.Contains(student));

                                    sw.WriteLine($"{student.LastName};{student.FirstName};{studentInstitute.Name};{studentCourse.Number};{studentGroup.Name};{grades}");
                                }
                            }
                        }
                    }
                }
                Console.WriteLine($"Данные сохранены в файл {filename}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при сохранении файла: {ex.Message}");
            }
        }

        // Вывод всех студентов
        static void DisplayAllStudents()
        {
            if (allStudents.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }

            Console.WriteLine("СПИСОК ВСЕХ СТУДЕНТОВ:");
            Console.WriteLine("==================================================================================");
            Console.WriteLine("| Фамилия | Имя | Институт | Курс | Группа | Оценки | Ср. балл |");
            Console.WriteLine("==================================================================================");

            foreach (var institute in institutes)
            {
                foreach (var course in institute.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        foreach (var student in group.Students)
                        {
                            string grades = string.Join(", ", student.Grades);
                            Console.WriteLine($"| {student.LastName,-8} | {student.FirstName,-6} | {institute.Name,-9} | {course.Number,-4} | {group.Name,-6} | {grades,-8} | {student.AverageGrade,-8:F2} |");
                        }
                    }
                }
            }
            Console.WriteLine("==================================================================================");
        }

        // Поиск и удаление студентов с 2+ двойками
        static void FindAndRemoveStudentsWithTwoOrMoreTwos()
        {
            var studentsToRemove = allStudents.Where(s => s.TwosCount >= 2).ToList();

            if (studentsToRemove.Count == 0)
            {
                Console.WriteLine("Студентов с двумя и более двойками не найдено.");
                return;
            }

            Console.WriteLine("НАЙДЕНЫ СТУДЕНТЫ С 2+ ДВОЙКАМИ:");
            Console.WriteLine("==============================================================");

            foreach (var student in studentsToRemove)
            {
                // Находим информацию о студенте
                var institute = institutes.First(i => i.Students.Contains(student));
                var course = institute.Courses.First(c => c.Groups.Any(g => g.Students.Contains(student)));
                var group = course.Groups.First(g => g.Students.Contains(student));

                string grades = string.Join(", ", student.Grades);
                Console.WriteLine($"{student.LastName} {student.FirstName} - {institute.Name}, {course.Number} курс, группа {group.Name}");
                Console.WriteLine($"Оценки: {grades} (Двоек: {student.TwosCount})");
                Console.WriteLine("--------------------------------------------------------------");
            }

            Console.Write($"\nУдалить этих {studentsToRemove.Count} студентов? (y/n): ");
            string confirmation = Console.ReadLine();

            if (confirmation.ToLower() == "y")
            {
                // Удаляем студентов из всех групп, институтов и общего списка
                foreach (var student in studentsToRemove)
                {
                    foreach (var institute in institutes)
                    {
                        institute.Students.Remove(student);
                        foreach (var course in institute.Courses)
                        {
                            foreach (var group in course.Groups)
                            {
                                group.Students.Remove(student);
                            }
                        }
                    }
                    allStudents.Remove(student);
                }

                Console.WriteLine("Студенты успешно удалены!");
                SaveDataToFile("students.txt");
            }
            else
            {
                Console.WriteLine("Удаление отменено.");
            }
        }

        // Добавление нового студента
        static void AddNewStudent()
        {
            Console.WriteLine("ДОБАВЛЕНИЕ НОВОГО СТУДЕНТА:");

            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();

            Console.Write("Имя: ");
            string firstName = Console.ReadLine();

            Console.Write("Институт: ");
            string instituteName = Console.ReadLine();

            Console.Write("Курс: ");
            if (!int.TryParse(Console.ReadLine(), out int courseNumber))
            {
                Console.WriteLine("Неверный формат курса!");
                return;
            }

            Console.Write("Группа: ");
            string groupName = Console.ReadLine();

            Console.WriteLine("Введите оценки через запятую (например: 5,4,3,5): ");
            string gradesInput = Console.ReadLine();
            string[] gradeStrings = gradesInput.Split(',');

            // Создаем студента
            Student student = new Student
            {
                LastName = lastName,
                FirstName = firstName
            };

            foreach (string gradeStr in gradeStrings)
            {
                if (int.TryParse(gradeStr.Trim(), out int grade) && grade >= 2 && grade <= 5)
                {
                    student.AddGrade(grade);
                }
            }

            // Находим или создаем институт
            var institute = institutes.FirstOrDefault(i => i.Name == instituteName);
            if (institute == null)
            {
                institute = new Institute { Name = instituteName };
                institutes.Add(institute);
            }

            // Находим или создаем курс
            var course = institute.Courses.FirstOrDefault(c => c.Number == courseNumber);
            if (course == null)
            {
                course = new Course { Number = courseNumber };
                institute.Courses.Add(course);
            }

            // Находим или создаем группу
            var group = course.Groups.FirstOrDefault(g => g.Name == groupName);
            if (group == null)
            {
                group = new Group { Name = groupName };
                course.Groups.Add(group);
            }

            // Добавляем студента
            group.Students.Add(student);
            institute.Students.Add(student);
            allStudents.Add(student);

            Console.WriteLine("Студент успешно добавлен!");
        }

        // Вывод информации об институтах и курсах
        static void DisplayInstitutesAndCourses()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет данных об институтах.");
                return;
            }

            Console.WriteLine("ИНФОРМАЦИЯ ОБ ИНСТИТУТАХ И КУРСАХ:");
            Console.WriteLine("================================================");

            foreach (var institute in institutes)
            {
                Console.WriteLine($"Институт: {institute.Name}");
                Console.WriteLine($"Всего студентов: {institute.Students.Count}");
                Console.WriteLine("Курсы и группы:");

                foreach (var course in institute.Courses)
                {
                    Console.WriteLine($"  {course.Number} курс:");
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine($"    Группа {group.Name}: {group.Students.Count} студентов");
                    }
                }
                Console.WriteLine("------------------------------------------------");
            }
        }
    }
}