using JaratKezeloProject;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjec
{
    internal class JaratKezelo
    {
        List<Jarat> jaratok = new List<Jarat>();


        public void UjJarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas, int keses)
        {
            if (indulas < DateTime.Now)
            {
                throw new ArgumentException("A járat indulási ideje nem lehet a múltban!");
            }


            foreach (var jarat in jaratok)
            {
                if (jarat.Jaratszam1 == jaratSzam)
                {
                    throw new InvalidOperationException("Már létezik ilyen járatszámú járat!");
                }
            }

            Jarat ujJarat = new Jarat(jaratSzam, repterHonnan, repterHova, indulas, keses);
            jaratok.Add(ujJarat);
        }

        public void Keses(string jaratSzam, int keses)
        {


            foreach (var jarat in jaratok)
            {
                if (jarat.Jaratszam1 == jaratSzam)
                {
                    jarat.Keses1 += keses;

                }
                else
                {
                    throw new ArgumentException();
                }
            }

        }

        public DateTime MikorIndul(string jaratSzam)
        {
            foreach (var jarat in jaratok)
            {
                if (jarat.Jaratszam1 == jaratSzam)
                {
                    return jarat.Indulas1;
                }
            }
            throw new ArgumentException("Nincs ilyen járat!");

        }
    }
}
