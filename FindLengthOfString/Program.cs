namespace FindLengthOfString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A1
            Console.Write("Enter a String: ");
            string str = Console.ReadLine();        //get string from user
            int count = 0;                          //initialize count variable to zero
            for (int i = 0; i < str.Length; i++)
            {
                count += 1;                         //increse count
            }
            Console.WriteLine("Length of String is " + count);  //display length of string
            Console.ReadKey();
            #endregion

        }
    }
}
