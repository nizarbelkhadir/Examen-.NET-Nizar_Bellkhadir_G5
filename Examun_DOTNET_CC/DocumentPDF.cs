using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class DocumentPDF : Document
    {
        public int TailleEnMo { get; set; }

        public DocumentPDF (string titre, string auteur, int annee, int nombre)
            : base(titre, auteur, annee)
        {
            this.TailleEnMo = nombre;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"📑 [PDF] {this.Titre}");
            Console.WriteLine($"   🖊️  Auteur: {this.Auteur}");
            Console.WriteLine($"   📆 Créé en: {this.Annee}");
            Console.WriteLine($"   💾 Taille: {this.TailleEnMo} Mo");
            Console.WriteLine("   " + new string('-', 40));
        }
    }
}
