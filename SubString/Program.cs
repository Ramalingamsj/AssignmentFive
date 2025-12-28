namespace SubString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A6
            Console.WriteLine("Enter a String: ");
            string str = Console.ReadLine();        //get string from user
            string substring = "";                  //initialize substring to empty
            for (int i = 2; i < str.Length - 1; i++)    // loop from 3rd character to second last character
            {   
                substring += str[i];                    //add character to substring
            }
            Console.WriteLine("Substring " + substring);    //display substring
            Console.ReadKey();
            #endregion
        }
    }
}
