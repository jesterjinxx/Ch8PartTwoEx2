namespace Ch8PartTwoEx2
{
    public delegate double ProductDel(double a, double b);
    public class MathSolutions
    {
        public double GetSum(double x, double y)
        {
            return x + y;
        }
        public double GetProduct(double a, double b)
        {
            return a * b;
        }
        public void GetSmaller(double a, double b)
        {
            if (a < b)
                Console.WriteLine($" {a} is smaller than {b}");
            else if (b < a)
                Console.WriteLine($" {b} is smaller than {a}");
            else
                Console.WriteLine($" {b} is equal to {a}");
        }
        static void Main(string[] args)
        {
            // create a class object
            MathSolutions answer = new MathSolutions();
            Random r = new Random();
            double num1 = Math.Round(r.NextDouble() * 100);
            double num2 = Math.Round(r.NextDouble() * 100);

            //Func for getsum
            Func<double, double, double> sumDel = answer.GetSum;
            //custom delegate for getproduct
            ProductDel productDel = answer.GetProduct;
            //action delegate for getsmaller
            Action<double, double> smallerDel = answer.GetSmaller;

            Console.WriteLine($" {num1} + {num2} = {sumDel(num1, num2)}");
            Console.WriteLine($" {num1} * {num2} = {productDel(num1, num2)}");
            smallerDel(num1, num2);
        }
    }
}
