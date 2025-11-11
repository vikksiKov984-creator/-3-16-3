using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПОИИ3_16_3
{
    internal class Money

    {
        private int rubles;
        private int kopecks;

        
        public Money(int rubles, int kopecks)
        {
            this.rubles = rubles;
            this.kopecks = kopecks;
            Normalize(); 
        }

        
        private void Normalize()
        {
            if (kopecks >= 100)
            {
                rubles += kopecks / 100;
                kopecks %= 100;
            }
            else if (kopecks < 0)
            {
                rubles -= Math.Abs(kopecks) / 100 + (Math.Abs(kopecks) % 100 == 0 ? 0 : 1);
                kopecks = (kopecks % 100 + 100) % 100;
            }
        }

       
        public static Money operator +(Money m1, Money m2)
        {
            return new Money(m1.rubles + m2.rubles, m1.kopecks + m2.kopecks);
        }

       
        public static bool operator ==(Money m1, Money m2)
        {
            if (ReferenceEquals(m1, m2)) return true; 
            if (ReferenceEquals(m1, null) || ReferenceEquals(m2, null)) return false; 
            return m1.rubles == m2.rubles && m1.kopecks == m2.kopecks;
        }
        public static bool operator !=(Money m1, Money m2)
        {
            return (m1 == m2);
        }

    }
}
