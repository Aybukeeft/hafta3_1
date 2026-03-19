using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Queue<string> kuyruk = new Queue<string>();

        
        kuyruk.Enqueue("Ali");
        kuyruk.Enqueue("Ayşe");
        kuyruk.Enqueue("Mehmet");
        kuyruk.Enqueue("Zeynep");

        
        Console.WriteLine("Sıradaki ilk müşteri: " + kuyruk.Peek());

        
        Console.WriteLine("Hizmet verildi: " + kuyruk.Dequeue());
        Console.WriteLine("Hizmet verildi: " + kuyruk.Dequeue());

        
        Console.WriteLine("\nKalan müşteri sayısı: " + kuyruk.Count);

        
        Console.WriteLine("Kuyruktaki kişiler:");
        foreach (string musteri in kuyruk)
        {
            Console.WriteLine(musteri);
        }
    }
}