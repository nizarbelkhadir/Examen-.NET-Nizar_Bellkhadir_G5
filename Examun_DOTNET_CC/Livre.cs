using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Livre : Document
    {
        public int Nb_pages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            this.Nb_pages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"📖 [LIVRE] {this.Titre}");
            Console.WriteLine($"   ✍️  Écrit par: {this.Auteur}");
            Console.WriteLine($"   📅 Publication: {this.Annee}");
            Console.WriteLine($"   📄 Pages: {this.Nb_pages}");
            Console.WriteLine("   " + new string('-', 40));
        }
    }
}
