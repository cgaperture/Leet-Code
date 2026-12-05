namespace LeetCodeMastery1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Safe Sum Test: {SafeSum([int.MaxValue, int.MaxValue, 1])}");

            int[] result = LetterCounts("hello");

            for (int i = 0; i < 26; i++)
            {
                if (result[i] > 0)
                {
                    Console.WriteLine($"{(char)('a' + i)}: {result[i]}");
                }
            }

            int lo = 2_000_000_000;
            int hi = 2_147_483_647;

            // If lo and hi are near the integer limit, and you add them and then divide them by two, you will cause an integer overflow.
            // C# doesn't report an exception when this happens, the value will wrap around and become negative.
            
            Console.WriteLine(Midpoint(lo, hi));
            Console.WriteLine((lo + hi) / 2);

            Console.WriteLine(IsPermutation("listen", "silent"));
            Console.WriteLine(IsPermutation("abc", "abd"));
            Console.WriteLine(IsPermutation("aab", "abb"));
            Console.WriteLine(IsPermutation("abc", "abcd"));
            Console.WriteLine(IsPermutation("", ""));

            Console.WriteLine(IsPermutation("aab", "aba"));
            Console.WriteLine(IsPermutation("aa", "aa"));
            Console.WriteLine(IsPermutation("aa", "ab"));

            
        }

        static long SafeSum(int[] nums)
        {
            long sum = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
            }

            return sum;
        }

        static int[] LetterCounts(string s)
        {
            int[] counts = new int[26];

            for (int i = 0; i < s.Length; i++)
            {
                char letter = s[i];
                int index = letter - 'a';

                counts[index]++;
            }

            return counts;
        }

        static int Midpoint(int lo, int hi)
        {
            int mid = lo + (hi - lo) / 2;

            return mid;
        }

        // Time:    O(n)
        // Space:   O(1)
        static bool IsPermutation(string a, string b)
        {
            if (a.Length != b.Length) return false;

            int[] countsA = LetterCounts(a);
            int[] countsB = LetterCounts(b);

            for (int i = 0; i < 26; i++)
            {
                if (countsA[i] != countsB[i]) return false;
            }

            return true;
        }
    }
}
