using System;
using System.Collections.Generic;

namespace libPizza
{
    public class Gestion
    {
        private List<Client> mesClients;
        private List<Pizza> mesPizzas;
        private List<Commande> mesCommandes;

        public Gestion()
        {
            mesClients = new List<Client>();
            mesPizzas = new List<Pizza>();
            mesCommandes = new List<Commande>();
        }

        public void AjouterNouveauClient(string nom, string prenom, string adresse, string codePostal, string ville, string telephone)
        {
            Client c = new Client(nom, prenom, adresse, codePostal, ville, telephone);
            mesClients.Add(c);
        }

        public void AjouterNouvellePizza(string nomPizza)
        {
            Pizza p = new Pizza(nomPizza);
            mesPizzas.Add(p);
        }

        public int AjouterCommande(Client client)
        {
            Commande cmd = new Commande(client);
            mesCommandes.Add(cmd);
            return cmd.GetNumCommande();
        }

        public void AjouterPizzaDansCommande(int numCommande, Pizza pizza)
        {
            foreach (Commande cmd in mesCommandes)
            {
                if (cmd.GetNumCommande() == numCommande)
                {
                    cmd.AjouterNouvellePizza(pizza);
                }
            }
        }

        public List<Client> GetListClient()
        {
            return mesClients;
        }

        public List<Pizza> GetListPizza()
        {
            return mesPizzas;
        }

        public Client GetClient(string nom)
        {
            foreach (Client c in mesClients)
            {
                if (c.Nom == nom) return c;
            }
            return null;
        }

        public Pizza GetPizza(string nomPizza)
        {
            foreach (Pizza p in mesPizzas)
            {
                if (p.GetPizza() == nomPizza) return p;
            }
            return null;
        }

        public Commande GetCommande(int num)
        {
            foreach (Commande cmd in mesCommandes)
            {
                if (cmd.GetNumCommande() == num) return cmd;
            }
            return null;
        }

        public void AfficherCommande(int num)
        {
            Commande cmd = GetCommande(num);
            if (cmd != null)
            {
                Console.WriteLine(cmd.ToString());
            }
            else
            {
                Console.WriteLine("Commande introuvable !");
            }
        }
    }
}
