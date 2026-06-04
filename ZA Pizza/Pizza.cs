using System;
using System.Collections.Generic;

namespace ZA_Pizza
{
    internal class Pizza
    {
        // 1. Полета
        private string name;
        private Dough dough;
        private List<Topping> toppings;

        // 2. Свойства
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 15)
                {
                    throw new ArgumentException("Pizza name should be between 1 and 15 symbols.");
                }

                name = value;
            }
        }

        // 3. Конструктор
        public Pizza(string name, Dough dough, int toppingsCount)
        {
            if (toppingsCount < 0 || toppingsCount > 10)
            {
                throw new ArgumentException("Number of toppings should be in range [0..10].");
            }

            Name = name;
            this.dough = dough;
            toppings = new List<Topping>();
        }

        // 4. Методи

        // Добавя топинг към пицата
        public void AddTopping(Topping topping)
        {
            toppings.Add(topping);
        }

        // Изчислява общите калории: тесто + всички топинги
        public double TotalCalories()
        {
            double calories = dough.TotalCalories();

            foreach (Topping topping in toppings)
            {
                calories += topping.TotalCalories();
            }

            return calories;
        }
    }
}
