using System.Diagnostics.CodeAnalysis;

namespace C48_G03_C_044
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion

            #region Q2
            int[,] shelfCopies = {
                { 3 , 5},
                { 1 , 4}
            };
            Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Q3
            PrintWelcomeMessage();
            #endregion

            #region Q4
            PrintBookTitle("Clean Code");
            #endregion

            #region Q5
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);//400
            //                         //cuz int is a value type so the method just copy the number to a new varible  
            #endregion

            #region Q6
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]); //20.5
            ////here array is a refrance type so the method deal with the address of data
            #endregion

            #region Q7
            //int pages = 400;
            //AddBonusPagesByRef( ref pages);
            //Console.WriteLine(pages);//450
            ////cuz here we send the refrance of the pages varible  
            #endregion

            #region Q8
            //double[] prices = { 1, 2, 3, 4 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);
            //foreach (double num in prices)
            //{
            //    Console.Write($"{num}  ");
            //}
            //Console.WriteLine();
            #endregion

            #region Q9
            TryGetPrice("Clean Code", out double price);
            Console.WriteLine(price);
            #endregion

            #region Q10
            PrintBookInfo("SQL");
            PrintBookInfo("LINQ", 200);
            #endregion

            #region Q11
            PrintBookInfo(pages: 500, title: "clean Code");
            #endregion

            #region Q12
            PrintAllTitles("SQL", "JAVA", "C++", "Clean Code");
            #endregion
        }
        #region Q3Fun
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }
        #endregion

        #region Q4Fun
        static void PrintBookTitle(string title)
        {
            Console.WriteLine($"Book title: {title}");
        }
        #endregion

        #region Q5Fun
        static void AddBonusPages(int pages)
        {
            pages = pages + 50;
        }
        #endregion

        #region Q6Fun
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }
        #endregion

        #region Q7Fun
        static void AddBonusPagesByRef(ref int pages)
        {
            pages = pages + 50;
        }
        #endregion

        #region Q8Fun
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
        #endregion

        #region Q9Fun
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }
        #endregion

        #region Q10Fun
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book Title: {title} and the pages is: {pages} ");
        }
        #endregion

        #region Q12Fun
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles) Console.WriteLine(title);
        }
    }
    #endregion
}
