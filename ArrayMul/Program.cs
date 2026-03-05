using System;

namespace ArrayMul
{
    public class Program
    {
static void Main(string[] args)
    {

        float[,] a = new float[2, 2];
        float[] b = new float[2];
        float[] result = new float[2];

        a[0, 0] = Convert.ToSingle(args[0]);
        a[0, 1] = Convert.ToSingle(args[1]);
        a[1, 0] = Convert.ToSingle(args[2]);
        a[1, 1] = Convert.ToSingle(args[3]);

        b[0] = Convert.ToSingle(args[4]);
        b[1] = Convert.ToSingle(args[5]);

        for (int i = 0; i < a.GetLength(0) ; i++)
        {
            result[i] = 0;
            for (int j = 0; j < b.GetLength(0); j++)
            {
                result[i] += a[i, j] * b[j];
            }
        }
        
        foreach (float r in result)
        {
            Console.WriteLine($"| {r,7:F2} |");
        }
    }
}
}