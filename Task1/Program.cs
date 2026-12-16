using System.ComponentModel.Design;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region ქართული 
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.Unicode;
            #endregion

            #region subTask1
            //Console.WriteLine("შეიყვანეთ ასაკი: ");
            //bool isValidAge = byte.TryParse(Console.ReadLine(), out byte age);
            //if (!isValidAge || age>=120 || age<=0)
            //{
            //    { Console.WriteLine("გთხოვთ შეიყვენეთ სწორი მონაცემი."); }

            //}
            //else if (age < 18)
            //{
            //    Console.WriteLine("სამწუხაროდ ხმის მიცემის უფლება ჯერ არ გაქვთ.");
            //}
            //else
            //    Console.WriteLine("გილოცავ! ხმის მიცემის უფლება გაქვთ!");
            #endregion

            #region subTask2
            //Console.WriteLine("შეიყვანეთ პირველი რიცხვი: ");
            //if (!int.TryParse(Console.ReadLine(), out int a))
            //{
            //    Console.WriteLine("გთხოვთ შეიყვანოთ სწორი მონაცემი.");
            //    return;
            //}

            //Console.WriteLine("შეიყვანეთ მეორე რიცხვი: ");
            //if (!int.TryParse(Console.ReadLine(), out int b))
            //{
            //    Console.WriteLine("გთხოვთ შეიყვანოთ სწორი მონაცემი.");
            //    return;
            //}

            //Console.WriteLine("შეიყვანეთ მესამე რიცხვი: ");
            //if (!int.TryParse(Console.ReadLine(), out int c))
            //{
            //    Console.WriteLine("გთხოვთ შეიყვანოთ სწორი მონაცემი.");
            //    return;
            //}

            //int max = a;
            //string answer = "პირველი";

            //if (b > max)
            //{
            //    max = b;
            //    answer = "მეორე";
            //}

            //if (c > max)
            //{
            //    max = c;
            //    answer = "მესამე";
            //}

            //Console.WriteLine($"{answer} რიცხვი მაქსიმალურია წარმოდგენილ რიცხვებს შორის.");
            #endregion

            #region subTask3

            //Console.WriteLine("შეიყვანეთ პირველი რიცხვი: ");
            //if (!int.TryParse(Console.ReadLine(), out int a))
            //{
            //    Console.WriteLine("შეიყვანეთ ვალიდური რიცხვი: ");
            //    return;
            //}
            //Console.WriteLine("შეიყვანეთ მეორე რიცხვი: ");
            //if (!int.TryParse(Console.ReadLine(), out int b))
            //{
            //    Console.WriteLine("შეიყვანეთ ვალიდური რიცხვი: ");
            //    return;
            //}

            //if (a != b)
            //{
            //    Console.WriteLine(a + b);
            //}
            //else { Console.WriteLine((a + b) * 3);  
            //}
                
            #endregion
        }
    }
}

