using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadatak_37
{
    class Student
    {
        public string ime;
        private static int brojStudenata = 0;
        public Student(string ime)
        {
            this.ime = ime;
            brojStudenata++;
        }
        public static int VratiBrojSudenata()
        {
            return brojStudenata;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Marko");
            Student s2 = new Student("Ana");
            Console.WriteLine("Broj studenata: " + Student.VratiBrojSudenata());
            Console.ReadKey();
        }
    }
}