namespace CountAllData
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 5A5
            Console.Write("Enter a String: ");
            string str = Console.ReadLine();        //get string from user
            int alphabets = 0;                      //initialize alphabets count
            int special_characters = 0;             //initialize special characters count
            int digits = 0;                         //initialize digits count
            for (int i = 0; i < str.Length; i++)    //loop through string
            {   
                if (char.IsLetter(str[i]))          //check for alphabet
                {
                    alphabets += 1;                 //increase alphabet count
                }
                else if (char.IsDigit(str[i]))      //check for digit
                {
                    digits += 1;                    //increase digit count
                }
                else
                {
                    special_characters += 1;        //increase special character count
                }
            }
            Console.WriteLine("Alphabets: " + alphabets);
            Console.WriteLine("Digits: " + digits);                 //print counts
            Console.WriteLine("Special Characters: " + special_characters);
            Console.ReadKey();
            #endregion

        }
    }
}
