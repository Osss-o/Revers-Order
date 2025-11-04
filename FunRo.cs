
namespace TestOop
{
    public class ReversArray

    {
        public int[] Rev(int[] num)

        {
            for (int i = 0; i < 3; i++)
            {
                num[i] = Convert.ToInt32(Console.ReadLine());
            }
            Array.Reverse(num);

            Console.WriteLine("Numbers in reverse order are:");
            foreach (var item in num)
            {
                Console.WriteLine(item);

            }
            return num;

        }

    }
}
