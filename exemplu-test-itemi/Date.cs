using System.Collections.Generic;
using System.IO;

namespace ExempluTestItemi
{
    public static class Date
    {
        public static List<Item> CitesteItemi(string cale, out int sarite)
        {
            List<Item> itemi = new List<Item>();
            sarite = 0;
            string[] linii = File.ReadAllLines(cale);
            foreach (string linie in linii)
            {
                if (linie.Trim().Length == 0)
                {
                    continue;
                }

                string[] camp = linie.Split('*');
                int tip;
                if (camp.Length != 7 || !int.TryParse(camp[0], out tip) || tip < 1 || tip > 4
                    || camp[1].Trim().Length == 0 || camp[6].Trim().Length == 0)
                {
                    sarite++;
                    continue;
                }

                itemi.Add(new Item
                {
                    Tip = tip,
                    Enunt = camp[1],
                    Variante = new string[] { camp[2], camp[3], camp[4], camp[5] },
                    Raspuns = camp[6]
                });
            }
            return itemi;
        }
    }
}
