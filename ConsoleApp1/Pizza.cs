

namespace ConsoleApp1
{
    internal class Pizza:Food
    {
        public int Radius { get; set; }
        public bool Hot{ get; set; }
        
        public override double CalcPrice()
        {
            double area = Math.PI * Radius * Radius;
            if (Hot)
            {
                return (area*0.1)+1.15;
            }
            else
            {
                return area*0.1;
            }
        }

    }
}