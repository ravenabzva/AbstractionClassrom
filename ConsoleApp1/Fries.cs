

namespace ConsoleApp1
{
    internal class Fries : Food
    {
        public bool Salty { get; set; }
        public int Weight { get; set; }

        public override double CalcPrice()
        {

            if (Salty)
            {
                return Weight + 0.8;
            }
            else
            {
               return Weight;
            }

        }

        
    }
}
