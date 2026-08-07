using System.Collections.Concurrent;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Channels;

namespace learning_test
{
    internal class Book

    {
        public int Pages = 200;
        public string Title = "Power law";

        internal class Program
        {
            static void Main(string[] args)
            {
                //QUESTION1:BOXING AND CREATING OBJECT WITHOUT OVVERRIDING TOSTRING METHOD
                Book mybook = new Book();
                object obj = mybook;
                Console.WriteLine(obj);


                //QUESTION2:UNBOXING
                Book unboxedBook = (Book)obj;
                Console.WriteLine(unboxedBook.Title);
                Console.WriteLine(unboxedBook.Pages);
                
                //QUESTION3: 4 UNIVERSAL METHODS 
                //-CALLING TOSTRING()
                Console.WriteLine(mybook.ToString());
                //-calling eqaul()
                Console.WriteLine(mybook.Equals(mybook));
                //-calling gethash code()
                Console.WriteLine(mybook.GetHashCode());
                //-calling gettype code()
                Console.WriteLine(mybook.GetType());


                //--question of eception handling--
                try
                {
                    int num1 = 10;
                    int num2 = 0;
                    int devision = num1 / num2;

                }
                catch (Exception)
                {

                    Console.WriteLine("Cannot devide by zero");

                }
                finally
                {



                    Console.WriteLine("Done");

                
                
                }

                //question5--- declare an int pages=300
                int pages = 300;
                double doulepages = pages;
                Console.WriteLine("doublepages");


                //question6-- declare a double price = 49.99,convert it into int by using cast
                double price = 49.99;
                int intprice = (int)price;
                Console.WriteLine("intprice");

                //question7--Given string pagesText="464";convert it to int using convert class
                string pagestext = "464";
                int pagesnum = Convert.ToInt32(pagestext);
                Console.WriteLine(pagesnum);

                //question8-- converet from string to int using int parse
                string yeartext = "2025";
                int year = int.Parse(yeartext);
                Console.WriteLine(year);

                //question9--given intpages=464,convert it into astring using tostring().......
                int Pages = 464;
                string PAGESTR = pages.ToString();
                Console.WriteLine(PAGESTR.GetType());

                //QUESTION10--declare intcopies=100;box it intro object variable,then unbox it back into anew int variable,print both
                int copies = 100;
                object boxedcopies = copies;
                int unboxedcopies = (int)boxedcopies;
                Console.WriteLine("boxed Object:{boxedCopies}");
                Console.WriteLine("unboxed Int:{unboxedCopies}");

                //question11--declare an int?year..........
                int?  year   = null;
                Console.WriteLine("has value?{year.Hasvalue}");
                year = 2023;
                Console.WriteLine("value:{year.value");
                //QUESTION12--DECLARE A STRING?REVEIWER=NULL;PRINT ITSNNULL.
                string? reviewer = null;
                Console.WriteLine($"is reviewer null?{reviewer == null}");

                //question12--
                Book?book = null;
                string? titel = book?.Title;
                Console.WriteLine("Book Title safely read:{title}");

                //QUESTION13--
                string? title = null;
                Console.WriteLine(title ?? "untitled");
                title ??= "untitled";
                Console.WriteLine($"Title after ??= is: {title}");

                //question14--
                string? name = "Ahmed";
                string confirmedname = name!;
                Console.WriteLine($"confirmed name:{confirmedname}");
                
                // assigment is over 



            }














        }
    }
}




































