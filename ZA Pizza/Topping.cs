using System;

namespace ZA_Pizza
{
    internal class Topping
    {
        // 1. Полета
        private string toppingType;
        private double weight;
        private string originalInput;

        // 2. Свойства
        public string ToppingType
        {
            get { return toppingType; }
            private set
            {
                // Замених директната проверка за null с IsNullOrWhiteSpace
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException($"Cannot place {originalInput} on top of your pizza.");

                // Нормализация и валидация (lowercase за проверка)
                string t = value.Trim().ToLower();
                if (t != "meat" && t != "veggies" && t != "cheese" && t != "sauce")
                    throw new ArgumentException($"Cannot place {originalInput} on top of your pizza.");

                toppingType = t;
            }
        }

        public double Weight
        {
            get { return weight; }
            private set
            {
                if (value < 1 || value > 50)
                    throw new ArgumentException($"{Capitalize(toppingType)} weight should be in the range [1..50].");
                weight = value;
            }
        }

        // 3. Конструктор
        public Topping(string type, double weight)
        {
            originalInput = type;
            ToppingType = type;
            Weight = weight;
        }

        // 4. Гетъри/методи
        // Гетър за калории на грам (2 * модификатор според типа)
        public double CaloriesPerGram => 2 * GetTypeModifier(toppingType);

        // Общо калории за този топинг
        public double TotalCalories() => CaloriesPerGram * Weight;

        // Помощна функция: връща модификатор за типа топинг
        private static double GetTypeModifier(string type)
        {
            string t = type.ToLower();
            if (t == "meat") return 1.2;
            if (t == "veggies") return 0.8;
            if (t == "cheese") return 1.1;
            if (t == "sauce") return 0.9;
            return 1.0;
        }

        // Помощен метод за форматиране на съобщения (Първа буква главна)
        private static string Capitalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpper(s[0]) + s.Substring(1).ToLower();
        }
    }
}
