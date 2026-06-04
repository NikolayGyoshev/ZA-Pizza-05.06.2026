using System;

namespace ZA_Pizza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Четем ред за пицата: "Pizza {name} {toppingsCount}"
            string pizzaLine = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pizzaLine))
                return;

            string[] pizzaParts = pizzaLine.Trim().Split(' ');
            if (pizzaParts.Length < 3)
                throw new ArgumentException("Invalid pizza input.");

            string name = pizzaParts[1];
            int toppingsCount = int.Parse(pizzaParts[2]);

            // Четем ред за тестото: "Dough {flourType} {bakingTechnique} {weight}"
            string doughLine = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(doughLine))
                throw new ArgumentException("Invalid type of dough.");

            string[] dparts = doughLine.Trim().Split(' ');
            if (dparts.Length < 4)
                throw new ArgumentException("Invalid type of dough.");

            double doughWeight = double.Parse(dparts[3]);
            Dough dough = new Dough(dparts[1], dparts[2], doughWeight);

            // Създаваме пица с разрешен брой горнитури 
            Pizza pizza = new Pizza(name, dough, toppingsCount);

            
            for (int i = 0; i < toppingsCount; i++)
            {
                string toppingLine = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(toppingLine))
                    throw new ArgumentException("Cannot place  on top of your pizza.");

                string[] tparts = toppingLine.Trim().Split(' ');
                if (tparts.Length < 3)
                    throw new ArgumentException("Invalid topping input.");

                double toppingWeight = double.Parse(tparts[2]);
                Topping topping = new Topping(tparts[1], toppingWeight);
                pizza.AddTopping(topping);
            }

            // Изчакаваме докато потребителят въведе END (без значение на малки/големи) и тогава отпечатай резултата
            string endLine = Console.ReadLine();
            while (!string.IsNullOrWhiteSpace(endLine) && endLine.Trim().ToLower() != "end")
            {
                endLine = Console.ReadLine();
            }

            Console.WriteLine($"{pizza.Name} - {pizza.TotalCalories():F2} Calories."); //:)
        }
    }
}
