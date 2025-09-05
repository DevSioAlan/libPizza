using System;
using System.Collections.Generic;

namespace libPizza
{
    public class Commande
    {
        private static int compteurCommande = 100;
        private int numCommande;
        private Client monClient;
        private List<Pizza> mesPizzas;
        public DateTime DateCommande { get; set; }
        public bool Aemporter { get; set; }

        public Commande(Client client)
        {
            compteurCommande++;
            numCommande = compteurCommande;
            monClient = client;
            mesPizzas = new List<Pizza>();
            DateCommande = DateTime.Now;
        }

        public void AjouterNouvellePizza(Pizza p)
        {
            mesPizzas.Add(p);
        }

        public int GetQuantiteTotalePizzas()
        {
            return mesPizzas.Count;
        }

        public int GetNumCommande()
        {
            return numCommande;
        }

        public override string ToString()
        {
            return "Commande #" + numCommande + " pour " + monClient.Nom +
                   " le " + DateCommande.ToString("dd/MM/yyyy HH:mm") +
                   " pour " + GetQuantiteTotalePizzas() + " pizzas";
        }
    }
}
