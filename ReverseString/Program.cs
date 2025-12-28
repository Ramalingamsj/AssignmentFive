namespace ReverseString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A2
            Console.Write("Enter a String: ");
            string str = Console.ReadLine();        //get string from user
            string reverse = "";                    //initialize reverse string to empty
            for (int i = str.Length - 1; i >= 0; i--)   //loop from end to start of string
            {
                reverse += str[i];                  //add to reverse string
            }
            Console.Write(reverse);                 //display reverse string
            Console.ReadKey();
            #endregion

        }
    }
}
