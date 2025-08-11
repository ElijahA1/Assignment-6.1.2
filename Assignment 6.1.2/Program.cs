namespace Assignment_6._1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
        static int[] moveZeros(int[] array) 
        {
            for (int i = 0; i < array.Length; i++) 
            {
                if (array[i] == 0) 
                {
                    for (int j = i+1;  j < array.Length; j++) 
                    {
                        (array[j], array[j]) = (array[j], array[i]);
                    }
                }
            }
        }
    }
}
