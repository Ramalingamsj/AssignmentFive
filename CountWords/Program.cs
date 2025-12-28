namespace CountWords
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A3
            Console.Write("Enter a String: ");
            string str = Console.ReadLine();        //get string from user
            int count = 0;                          //initialize count
            for (int i = 0; i < str.Length; i++)    //loop through string
            {
                if (str[i] == ' ')                  //check for space
                {
                    count += 1;                     //increase count
                }
            }
            Console.WriteLine("Number of words in string is " + (count + 1));       //display number of words
            Console.ReadKey();
            #endregion

        }
    }
}
