using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QLhocsinh
{
    class Student
    {
        public int Id { get; set; }       
        public string Name { get; set; }   
        public int Age { get; set; }      
        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return string.Format("Id: {0} | Tên: {1} | Tuổi: {2} ", Id, Name, Age);
        }
    }

    class Program
    {
        static void PrintList(IEnumerable<Student> students)
        {
            if (!students.Any())
            {
                Console.WriteLine("(Không có học sinh nào)");
                return;
            }
            foreach (var s in students)
            {
                Console.WriteLine(s);
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Student> students = new List<Student>
            {
                new Student(1, "Nam", 16),
                new Student(2, "Trung", 18),
                new Student(3, "Anh", 14),
                new Student(4, "AN", 17),
                new Student(5, "Hưng", 19),
                new Student(6, "Tài", 15)
            };

            Console.WriteLine("a. Danh sách toàn bộ học sinh:");
            var all = from s in students select s;           
            PrintList(all);

            Console.WriteLine("\nb. Học sinh có tuổi từ 15 đến 18:");
            var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18); 
            PrintList(age15to18);

            Console.WriteLine("\nc. Học sinh có tên bắt đầu bằng chữ \"A\":");
            var startWithA = from s in students
                             where s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                             select s;
            PrintList(startWithA);

            Console.WriteLine("\nd. Tổng tuổi của tất cả học sinh:");
            int totalAge = students.Sum(s => s.Age);
            Console.WriteLine(totalAge);

            Console.WriteLine("\ne. Học sinh có tuổi lớn nhất:");
            int maxAge = students.Max(s => s.Age);
            var oldest = students.Where(s => s.Age == maxAge); 
            PrintList(oldest);

            Console.WriteLine("\nf. Danh sách sau khi sắp xếp theo tuổi tăng dần:");
            var sorted = students.OrderBy(s => s.Age).ToList();
            PrintList(sorted);

            Console.ReadKey();
        }
    }
}