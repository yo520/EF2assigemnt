using EF2.Contexts;
using EF2.Models;

namespace EF2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiDbContext ItiContext = new ItiDbContext();
            Instructor instructor = new Instructor()
            {
                Name = "Saeed",
                Salary = 10000,
                Bonus = 50,
                Address = "Cairo",
                Hours_Rate = 50,
            };







            //Console.WriteLine(ItiContext.Entry<Instructor>(instructor).State);
            //ItiContext.Add(instructor);
            //Console.WriteLine(ItiContext.Entry<Instructor>(instructor).State);
            //ItiContext.SaveChanges();
            //var Instructor = ItiContext.instructors.FirstOrDefault(ins => ins.Id == 5);
            //Instructor.Name = "Mamdouh";
            //Console.WriteLine(ItiContext.Entry<Instructor>(Instructor).State);

            //ItiContext.Remove(Instructor);
            //Console.WriteLine(ItiContext.Entry<Instructor>(Instructor).State);

            //ItiContext.SaveChanges();


            Department department = new Department()
            {
                Name = "IT",
                HiringDate = DateTime.Now,
                InstId = 6
            };

            Console.WriteLine(ItiContext.Entry<Department>(department).State);
            ItiContext.Add(department);
            Console.WriteLine(ItiContext.Entry<Department>(department).State);
            ItiContext.SaveChanges();
        }
    }
}
