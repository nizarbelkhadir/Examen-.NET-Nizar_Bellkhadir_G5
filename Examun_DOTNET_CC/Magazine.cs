using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examun_DOTNET_CC
{
    public class Magazine : Document
    {
        public int Numero { get; set; }

        public Magazine(string titre, string auteur, int annee, int nombre)
            : base(titre, auteur, annee)
        {
            this.Numero = nombre;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"📰 [MAGAZINE] {this.Titre}");
            Console.WriteLine($"   👤 Rédacteur: {this.Auteur}");
            Console.WriteLine($"   🗓️  Année: {this.Annee}");
            Console.WriteLine($"   #️⃣  Édition N°{this.Numero}");
            Console.WriteLine("   " + new string('-', 40));
        }
    }
}
