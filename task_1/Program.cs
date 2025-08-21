using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Computer> computers = new List<Computer>()
            {
                new Computer() { Id = 1, Name = "Microsoft_home", Proc_type = "Intel_Core", Hz = 2.0, Op_memory = 16, Disk_vol = 512, Video_memory = 32, Summ = 80, Quantity = 2},
                new Computer() { Id = 2, Name = "Microsoft_business", Proc_type = "Intel_Core", Hz = 2.4, Op_memory = 32.4, Disk_vol = 1024, Video_memory = 16, Summ = 100, Quantity = 10 },
                new Computer() { Id = 3, Name = "Apple_home", Proc_type = "Apple_Core", Hz = 2.71, Op_memory = 64, Disk_vol = 32, Video_memory = 64, Summ = 200, Quantity = 31 },
                new Computer() { Id = 4, Name = "Apple_business", Proc_type = "Apple_Core", Hz = 2.0, Op_memory = 16.75, Disk_vol = 20, Video_memory = 16, Summ = 180, Quantity = 67 },
                new Computer() { Id = 5, Name = "Microsoft_procc", Proc_type = "Intel_Core", Hz = 1.2, Op_memory = 8, Disk_vol = 1024, Video_memory = 16.64, Summ = 120, Quantity = 13 },
                new Computer() { Id = 6, Name = "Microsoft_home", Proc_type = "Intel_Core", Hz = 4.8, Op_memory = 32.6, Disk_vol = 256, Video_memory = 32.7, Summ = 145, Quantity = 43 },
            };

            //Console.WriteLine("Введите название процессора");
            //string proc_name = Console.ReadLine();
            //List<Computer> computers_1 = computers.Where(x => x.Name == proc_name).ToList();
            //Print(computers_1);

            //Console.WriteLine("Введите объем оперативной памяти");
            //double op_memory = Convert.ToDouble(Console.ReadLine());
            //List<Computer> computers_2 = computers.Where(x => x.Op_memory >= op_memory).ToList();
            //Print(computers_2);

            //List<Computer> computers_3 = computers.OrderBy(x => x.Summ).ToList();
            //Print(computers_3);

            //IEnumerable<IGrouping<string, Computer>> computers_4 = computers.GroupBy(x => x.Proc_type);
            //foreach (IGrouping<string, Computer> cp in computers_4)
            //{
            //    Console.WriteLine(cp.Key);
            //    foreach (Computer c in cp)
            //    {
            //        Console.WriteLine($"Id: {c.Id}, Name: {c.Name}, Proc_type: {c.Proc_type}, Hz: {c.Hz}, " +
            //        $"Op_memory: {c.Op_memory}, Disk_vol: {c.Disk_vol}, Video_memory: {c.Video_memory}, " +
            //        $"Summ: {c.Summ}, Quantity: {c.Quantity}");
            //    }
            //}

            //Computer computers_5 = computers.OrderByDescending(x => x.Summ).FirstOrDefault();
            //Computer computers_6 = computers.OrderBy(x => x.Summ).FirstOrDefault();
            //Console.WriteLine($"Id: {computers_5.Id}, Name: {computers_5.Name}, Proc_type: {computers_5.Proc_type}, Hz: {computers_5.Hz}, " +
            //        $"Op_memory: {computers_5.Op_memory}, Disk_vol: {computers_5.Disk_vol}, Video_memory: {computers_5.Video_memory}, " +
            //        $"Summ: {computers_5.Summ}, Quantity: {computers_5.Quantity}");
            //Console.WriteLine();
            //Console.WriteLine($"Id: {computers_6.Id}, Name: {computers_6.Name}, Proc_type: {computers_6.Proc_type}, Hz: {computers_6.Hz}, " +
            //        $"Op_memory: {computers_6.Op_memory}, Disk_vol: {computers_6.Disk_vol}, Video_memory: {computers_6.Video_memory}, " +
            //        $"Summ: {computers_6.Summ}, Quantity: {computers_6.Quantity}");

            Console.WriteLine(computers.Any(x => x.Quantity >= 30));

            Console.ReadKey();
        }          

        static void Print(List<Computer> computers)
        {
            foreach (Computer comp in computers)
            {
                Console.WriteLine($"Id: {comp.Id}, Name: {comp.Name}, Proc_type: {comp.Proc_type}, Hz: {comp.Hz}, " +
                    $"Op_memory: {comp.Op_memory}, Disk_vol: {comp.Disk_vol}, Video_memory: {comp.Video_memory}, " +
                    $"Summ: {comp.Summ}, Quantity: {comp.Quantity}");
            }
            Console.WriteLine();
        }
    }
}