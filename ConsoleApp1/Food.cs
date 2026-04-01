

namespace ConsoleApp1
{
    internal abstract class Food
    {
        private DateTime createdProduct;
        private decimal cal;
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedProduct
        {
            get
            {
                return createdProduct;
            }
            set
            {
                if (value > DateTime.Now)
                {
                    Console.WriteLine("duzgun deyil");
                }
                else
                {
                    createdProduct = value;
                }
            }
        }
        public TimeSpan Time { get; set; }
        public decimal Cal
        {
            get
            {
                return cal;
            }
            set {
                if (value < 0)
                {
                    Console.WriteLine("0dan kicik ola bilmez");
                }
                else
                {
                    cal = value;
                }
            }
        }
        public abstract double CalcPrice();
    }
}