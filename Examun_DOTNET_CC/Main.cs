using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Message de bienvenue
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║     🎓 SYSTÈME DE GESTION DE BIBLIOTHÈQUE NUMÉRIQUE 🎓     ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║              Développé par: Nizar Belkhadir                ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("║              ✨ Bienvenue dans l'application ✨             ║");
            Console.WriteLine("║                                                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            Bibliotheques maBibliotheque = new Bibliotheques();
            bool quitter = false;

            while (!quitter)
            {
                //menu
                Console.WriteLine("\n╔══════════════════════════════════════════╗");
                Console.WriteLine("║   📚 SYSTÈME DE GESTION BIBLIOTHÈQUE   ║");
                Console.WriteLine("╚══════════════════════════════════════════╝");
                Console.WriteLine("  [1] ➕ Ajouter un nouveau document");
                Console.WriteLine("  [2] 📋 Afficher tous les documents");
                Console.WriteLine("  [3] 🔍 Rechercher par mot-clé");
                Console.WriteLine("  [4] 🗑️  Supprimer un document");
                Console.WriteLine("  [5] 💾 Sauvegarder dans un fichier");
                Console.WriteLine("  [6] 📂 Charger depuis un fichier");
                Console.WriteLine("  [7] 🚪 Quitter l'application");

                Console.Write("\n👉 Votre choix: ");
                string choix = Console.ReadLine();
                try
                {
                    switch (choix)
                    {
                        
                        // 1. AJOUTER UN DOCUMENT
                        case "1":
                            Console.WriteLine("\n┌─ TYPE DE DOCUMENT ─────────────┐");
                            Console.WriteLine("│  1️⃣  📖 Livre                  │");
                            Console.WriteLine("│  2️⃣  📰 Magazine                │");
                            Console.WriteLine("│  3️⃣  📑 Document PDF            │");
                            Console.WriteLine("└────────────────────────────────┘");
                            Console.Write("Sélection: ");
                            string type = Console.ReadLine();

                            Console.Write("Titre : ");
                            string titre = Console.ReadLine();

                            Console.Write("Auteur : ");
                            string auteur = Console.ReadLine();

                            Console.Write("Année : ");
                            int annee = int.Parse(Console.ReadLine());

                            Document doc = null;

                            if (type == "1")
                            {
                                Console.Write("Nombre de pages : ");
                                int pages = int.Parse(Console.ReadLine());
                                doc = new Livre( titre, auteur, annee, pages);
                            }
                            else if (type == "2")
                            {
                                Console.Write("Numéro du magazine : ");
                                int numero = int.Parse(Console.ReadLine());
                                doc = new Magazine( titre, auteur, annee, numero);
                            }
                            else if (type == "3")
                            {
                                Console.Write("Taille (Mo) : ");
                                int taille = int.Parse(Console.ReadLine());
                                doc = new DocumentPDF( titre, auteur, annee, taille);
                            }
                            else
                            {
                                Console.WriteLine("Type invalide.");
                                break;
                            }

                            maBibliotheque.AjouterDocument(doc);
                            Console.WriteLine("\n✅ Document ajouté avec succès à la bibliothèque!");
                            break;

                        // 2. AFFICHER TOUS
                        
                        case "2":
                            Console.WriteLine("\n════════════════════════════════════════════");
                            Console.WriteLine("       📚 CATALOGUE COMPLET");
                            Console.WriteLine("════════════════════════════════════════════");
                            maBibliotheque.AfficherTous();
                            break;

                        // 3. RECHERCHER
                        
                        case "3":
                            Console.Write("\n🔍 Entrez le mot-clé de recherche: ");
                            string mot = Console.ReadLine();
                            maBibliotheque.Rechercher(mot);
                            break;

                        // 4. SUPPRIMER

                        case "4":
                            Console.Write("\n🗑️  ID du document à supprimer: ");
                            Guid idASupprimer = Guid.Parse(Console.ReadLine());
                            maBibliotheque.SupprimerDocument(idASupprimer);
                            Console.WriteLine("\n✅ Suppression effectuée avec succès!");
                            break;

                        // 5. SAUVEGARDER

                        case "5":
                            Console.Write("\n💾 Chemin du fichier de sauvegarde: ");
                            string cheminS = Console.ReadLine();
                            maBibliotheque.Sauvegarder(cheminS);
                            Console.WriteLine("\n✅ Sauvegarde réalisée avec succès!");
                            break;

                        // 6. CHARGER
                        case "6":
                            Console.Write("\n📂 Chemin du fichier à charger: ");
                            string cheminC = Console.ReadLine();
                            maBibliotheque.Charger(cheminC);
                            break;

                        // 7. QUITTER

                        case "7":
                            quitter = true;
                            Console.WriteLine("\n👋 Merci d'avoir utilisé notre système. À bientôt!");
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    Console.WriteLine($"Erreur : {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Une erreur est survenue : {ex.Message}");
                }
            }
        }
    }

}
