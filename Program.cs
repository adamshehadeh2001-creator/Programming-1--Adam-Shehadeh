// See https://aka.ms/new-console-template for more information
// Name: Adam Shehadeh
// Date: February 2026

using System;

class Program
{
    static void Main()
    {
        int points = 0;

        Console.Write("Enter Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter years at current address: ");
        int address = int.Parse(Console.ReadLine());

        Console.Write("Enter Annual Income: ");
        int income = int.Parse(Console.ReadLine());

        Console.Write("Enter years at current Job: ");
        int job = int.Parse(Console.ReadLine());

        // Age
        if (age <= 20)
            points = points - 10;
        else if (age <= 30)
            points = points + 0;
        else if (age <= 50)
            points = points + 20;
        else
            points = points + 25;

        // Address
        if (address < 1)
            points = points - 5;
        else if (address <= 3)
            points = points + 5;
        else if (address <= 8)
            points = points + 12;
        else
            points = points + 20;

        // Income
        if (income <= 15000)
            points = points + 0;
        else if (income <= 25000)
            points = points + 12;
        else if (income <= 40000)
            points = points + 24;
        else
            points = points + 30;

        // Job
        if (job < 2)
            points = points - 4;
        else if (job <= 4)
            points = points + 8;
        else
            points = points + 15;

        // Result
        if (points <= 20)
            Console.WriteLine("No Card issued");
        else if (points <= 35)
            Console.WriteLine("Card issued with $500 credit limit");
        else if (points <= 60)
            Console.WriteLine("Card issued with $2000 credit limit");
        else
            Console.WriteLine("Card issued with $5000 credit limit");
    }
}

