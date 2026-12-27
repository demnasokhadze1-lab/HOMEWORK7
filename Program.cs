namespace HomeWork7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var output = firstTask(49, 71, 2);
            Console.WriteLine(output);

            var output2 = secondTask("AAAAAAAAAAAAAAAAAAAAAAAAbbbbbbCCCCCCCCccaaaa");
            Console.WriteLine(output2);

            var output3 = thirdTask("multiplication", "substraction");
            Console.WriteLine(output3);


            int number = 123456789;
            task5(number.ToString());


            var output6 = task6(new int[] { 1, 1, 3, 4, 5, 6, 7, 8, 9, 10 });
            Console.WriteLine(output6);


        }
        static int firstTask(int a, int b, int n)
        {
            var counter = 0;
            for (int i = 1; i <= b; i++)
            {
                var y = Math.Pow(i, n);
                if ((y >= a) && (y <= b))
                {
                    counter++;
                }
                else if (y > b)
                {
                    break;
                }
            }
            return counter;

        }
        static int secondTask(string input)
        {
            var cleanWord = input.ToUpper();
            var couples = 0;
            var symbols = cleanWord.Distinct().ToArray();
            foreach (var symbol in symbols)
            {
                var countedLetters = cleanWord.Count(x => x == symbol);
                var couple = countedLetters / 2;
                couples += couple;
            }
            return couples;
        }

        static string thirdTask(string firstWord, string SecondWord)
        {

            var x = firstWord.Length - 1;
            var y = SecondWord.Length - 1;
            var counter = 0;

            while (x >= 0 && y >= 0 && firstWord[x] == SecondWord[y])
            {
                counter++;
                x--;
                y--;
            }
            return counter > 0 ? firstWord.Substring(firstWord.Length - counter) : "No common suffix";
        }


        // me-4 davaleba






        static void task5(string number, int index = 0)
        {
            if (index == number.Length)
            {
                return;
            }

            Console.WriteLine($" {number[index]} ");
            task5(number, index + 1);
            Console.WriteLine($" {number[index]} ");
        }


        static bool task6(int[] nums)
        {

            Array.Sort(nums);
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] == nums[i - 1])
                    return true;
            }
            return false;
        }


    }
}
