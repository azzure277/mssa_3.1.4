namespace mssa_3._1._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] input = { 0, 2, 1, 1, 9, 1, 1 };
            int[] result = ReplaceFirstConsecutiveOnes(input);

            // Output array without using string.Join
            Console.Write("Output: [");
            for (int i = 0; i < result.Length; i++)
            {
                Console.Write(result[i]);
                if (i < result.Length - 1)
                    Console.Write(",");
            }
            Console.WriteLine("]");
        }

        static int[] ReplaceFirstConsecutiveOnes(int[] arr)
        {
            int[] result = (int[])arr.Clone();
            int count = 0;

            for (int i = 0; i < result.Length - 1; i++)
            {
                if (result[i] == 1 && result[i + 1] == 1)
                {
                    result[i] = 0;
                    result[i + 1] = 0;
                    count++;
                    // 
                    break;
                }
            }
            Console.WriteLine($"Consecutive pairs changed: {count}");
            return result;
        }
    }
}
