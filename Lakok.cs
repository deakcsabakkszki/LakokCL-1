using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LakokCL_1
{
    /*
     * Cím (város, utca házszám emelet/ajtó)
 Lakók száma
 Tulajdonos neve
 Lakás mérete
 Közösköltség tartozás (forint)
     */
    public class Lakok
    {
        public string cim {  get; private set; }
        public int lakokSzama {  get; private set; }
        public string tulajdonosNeve { get; private set; }
        public int lakasMerete { get; private set; }
        public int tartozas {  get; private set; }

        public Lakok(string cim, int lakokSzama, string tulajdonosNeve, int lakasMerete, int tartozas)
        {
            this.cim = cim;
            this.lakokSzama = lakokSzama;
            this.tulajdonosNeve = tulajdonosNeve;
            this.lakasMerete = lakasMerete;
            this.tartozas = tartozas;
        }

        public Lakok(string sor)
        {
            this.cim = sor.Split(",")[0] + sor.Split(",")[1];
            this.lakokSzama = int.Parse(sor.Split(',')[2]);    
            this.tulajdonosNeve = sor.Split(",")[3];
            this.lakasMerete = int.Parse(sor.Split(",")[4]);
            this.tartozas = int.Parse(sor.Split(",")[5]);
        }

        public bool Tartozik()
        {
            if (tartozas == 0)
                return false;
            else
                return true;
        }

        public bool TulZsufolt()
        {
            double maxLakokSzama = (lakasMerete - 40) / 4.0;
            if (maxLakokSzama >= lakokSzama)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        //public override string? ToString()
        //{
        //    return $"";
        //}
    }
}
