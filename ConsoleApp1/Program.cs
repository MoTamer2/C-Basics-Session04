using System.Linq.Expressions;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          #region  questin 1 
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);

            #endregion


          #region  questin 2
            int[,] shelf ={
                {3, 5} ,
                {1, 4}
                           };
            Console.WriteLine(shelf[1, 0]);
            #endregion

            printwelcomemassage();

            PrintBookTitle("clean code");

            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages); //400 


            double[] pricess = { 25.5, 40.0 };
            ApplyDiscount(pricess);
            Console.WriteLine(pricess[0]);


            int pagesref = 400;
            AddBonusPagesByRef(ref pagesref);
            Console.WriteLine(pagesref); // 450


            double[] pricerep = { 25.5, 40.0 };
            ReplaceArray(ref pricerep);

            Console.WriteLine(pricerep.Length); // 3
            //************************************************** 
            // Question 9 
            if (TryGetPrice("Clean Code", out double pricenew))
            {
                Console.WriteLine(pricenew); // 25.5
            }

            if (TryGetPrice("Other Book", out double otherPrice))
            {
                Console.WriteLine(otherPrice);
            }
            else
            {
                Console.WriteLine("Price not found.");
            }


            // Question 10

            PrintBookInfo("Clean Code");
            PrintBookInfo("The Pragmatic Programmer", 352);


            // Question 11
            PrintBookInfo(pagesbook: 352, title: "The Pragmatic Programmer");

            // Question 12
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Design Patterns");

        }
        #region  questin 3
        static void printwelcomemassage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion


          #region  questin 4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book Title: " + title);
        }
        #endregion


          #region  questin 5

        static void AddBonusPages(int pages)
        {
            pages += 50;
            
        }

        #endregion


          #region  questin 6
        static void ApplyDiscount(double[] pricess)
        {
            pricess[0] -= 5 ;

        }

        #endregion


          #region question 7

        static void AddBonusPagesByRef(ref int pagesref)
        {
            pagesref += 50;
        }
        #endregion


          #region question 8

        static void ReplaceArray(ref double[] pricerep)
        {
            pricerep = new double[] { 10.0, 12.5, 15.0 };
        }

        #endregion


          #region question 9

        static bool TryGetPrice(string title, out double pricenew)
        {
            if (title == "Clean Code")
            {
                pricenew = 25.5;
                return true;
            }

            pricenew = 0;
            return false;
        }

        #endregion


          #region question 10

        static void PrintBookInfo(string title, int pagesbook = 300)
        {
            Console.WriteLine($"{title}: {pagesbook} pages");
        }

        #endregion


          #region question 12


        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        #endregion
    }
}
