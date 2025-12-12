using System;
using System.Collections.Generic;
using System.Linq;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("PeopleProject.Tests")]

namespace PeopleProject
{
    public class People
    {
        private List<int> eletkorok;

        public People()
        {
            eletkorok = new List<int>();
        }

        public void UjSzemely(int eletkor)
        {
            if (eletkor < 0)
            {
                throw new ArgumentException("Az életkor nem lehet negatív.", nameof(eletkor));
            }
            eletkorok.Add(eletkor);
        }

        public double AtlagEletkor(int minEletkor, int maxEletkor)
        {
            if (minEletkor < 0 || maxEletkor < 0 || minEletkor > maxEletkor)
            {
                throw new ArgumentException("Érvénytelen életkor intervallum. Az életkornak pozitívnak kell lennie, és a minimum nem lehet nagyobb a maximumnál.");
            }

            var szurtEletkorok = eletkorok.Where(e => e >= minEletkor && e <= maxEletkor).ToList();

            if (szurtEletkorok.Count == 0)
            {
                throw new InvalidOperationException("Nincs személy az adott életkor intervallumban.");
            }

            return szurtEletkorok.Average();
        }

        internal List<int> Eletkorok => eletkorok;
    }
}