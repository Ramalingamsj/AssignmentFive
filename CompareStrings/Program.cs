namespace CompareStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A4
            Console.Write("Enter a String1: ");
            string str1 = Console.ReadLine();
            Console.Write("Enter a String2: ");         //get two string from user
            string str2 = Console.ReadLine();
            for (int i = 0; i < str1.Length; i++)       //loop through first string
            {
                if (str1[i] != str2[i])                 //compare each character of both strings
                {
                    Console.WriteLine("Strings are not equal"); //if not equal display message
                    Console.ReadKey();
                    return;                             //exit program
                }
            }
            Console.WriteLine("Strings are equal");     //if all characters are equal display message
            Console.ReadKey();
            #endregion

        }
    }
}
