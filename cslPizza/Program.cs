using libPizza;

namespace cslPizza
{
    class Program
    {
        static void Main(string[] args)
        {

            Gestion gestion = new Gestion();

            gestion.AjouterNouveauClient("Dupont", "Jean-fils", "85 Rue des malouins", "93600", "Aulnay/s", "0608070405 "); // Nom prénom adresse département ville et le numéro de tel j'ai fait comme dans  Client.cs
            Client client = gestion.GetClient("Dupont");


            gestion.AjouterNouvellePizza("Reine");
            gestion.AjouterNouvellePizza("Calzone");

            Pizza p1 = gestion.GetPizza("Reine");
            Pizza p2 = gestion.GetPizza("Calzone");

            int numCommande = gestion.AjouterCommande(client);


            gestion.AjouterPizzaDansCommande(numCommande, p1);
            gestion.AjouterPizzaDansCommande(numCommande, p2);


            gestion.AfficherCommande(numCommande);


            Console.ReadLine();
        }
    }
}
