using System;

namespace libPizza
{
    public class Pizza
    {
        private string nom;

        public Pizza(string nomPizza)
        {
            nom = nomPizza;
        }

        public string GetPizza()
        {
            return nom;
        }

        public override string ToString()
        {
            return nom;
        }
    }
}
