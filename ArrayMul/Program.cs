using System;

namespace ArrayMul
{
    public class Program
    {
static void Main(string[] args)
    {

        float[,] A = new float[2, 2];
        float[] b = new float[2];
        float[] result = new float[2];

        A[0, 0] = Convert.ToSingle(args[0]);
        A[0, 1] = Convert.ToSingle(args[1]);
        A[1, 0] = Convert.ToSingle(args[2]);
        A[1, 1] = Convert.ToSingle(args[3]);

        b[0] = Convert.ToSingle(args[4]);
        b[1] = Convert.ToSingle(args[5]);

        for (int i = 0; i < 2; i++)
        {
            result[i] = 0;
            for (int j = 0; j < 2; j++)
            {
                result[i] += A[i, j] * b[j];
            }
        }
        
        for (int i = 0; i < 2; i++)
        {
            Console.WriteLine($"| {result[i],7:F2} |");
        }
    }
}
}