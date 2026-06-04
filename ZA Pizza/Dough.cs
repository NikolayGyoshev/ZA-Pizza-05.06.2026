using System;

namespace ZA_Pizza
{
    internal class Dough
    {
        // 1. Полета (нормализирани стойности)
        private string flourType;
        private string bakingTechnique;
        private double weight;

        // 2. Свойства (за четене)
        public string FlourType
        {
            get { return flourType; }
        }

        public string BakingTechnique
        {
            get { return bakingTechnique; }
        }

        public double Weight
        {
            get { return weight; }
        }

        // 3. Конструктор — тук правим валидация и нормализация
        public Dough(string flour, string technique, double grams)
        {
            // Проверки за празен или whitespace низ
            if (string.IsNullOrWhiteSpace(flour))
                throw new ArgumentException("Invalid type of dough.");

            if (string.IsNullOrWhiteSpace(technique))
                throw new ArgumentException("Invalid type of dough.");

            string f = flour.Trim().ToLower();
            if (f != "white" && f != "wholegrain")
                throw new ArgumentException("Invalid type of dough.");

            string t = technique.Trim().ToLower();
            if (t != "crispy" && t != "chewy" && t != "homemade")
                throw new ArgumentException("Invalid type of dough.");

            if (grams < 1 || grams > 200)
                throw new ArgumentException("Dough weight should be in the range [1..200].");

            // Записваме нормализираните стойности
            flourType = f;
            bakingTechnique = t;
            weight = grams;
        }

        // 4. Методи

        // Връщаме общите калории за тестото
        public double TotalCalories()
        {
            double flourModifier = 1;

            if (flourType == "white")
                flourModifier = 1.5;

            double techniqueModifier = 1;

            if (bakingTechnique == "crispy")
                techniqueModifier = 0.9;
            else if (bakingTechnique == "chewy")
                techniqueModifier = 1.1;

            return 2 * weight * flourModifier * techniqueModifier;
        }
    }
}
