using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericstackEx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> queue  = new Stack<string>();
            queue  .Push("showkath");
            queue.Push("vaishu");
            queue.Push("Keerthi");
            queue.Push("teju");
            queue.Push("joshna");
            Console.WriteLine("queue elements are:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);

            }
            Console.WriteLine("pop an element" + queue.Pop());
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("peek an element" + queue.Peek());
            Console.WriteLine("count" + queue.Count);
            queue.Clear();
            Console.WriteLine("count" + queue.Count);

        }
    }
}
