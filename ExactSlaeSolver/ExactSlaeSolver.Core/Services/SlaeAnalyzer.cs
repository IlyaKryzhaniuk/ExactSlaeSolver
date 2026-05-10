
using System.IO;
using System.Text;
using ExactSlaeSolver.Core.Models;

namespace ExactSlaeSolver.Core.Services
{
    public class SlaeAnalyzer
    {
        public bool VerifySolution(double[,] A, double[] B, double[] X, double tolerance = 1e-6)
        {
            int n = B.Length;
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < n; j++)
                {
                    sum += A[i, j] * X[j];
                }
                if (Math.Abs(sum - B[i]) > tolerance) return false;
            }
            return true;
        }

        public ((double, double), (double, double)) GetLinePoints(double A, double B, double C, double xMin = -10, double xMax = 10)
        {
            if (Math.Abs(B) < 1e-10) 
                return ((C / A, -10), (C / A, 10));

            double y1 = (C - A * xMin) / B;
            double y2 = (C - A * xMax) / B;
            return ((xMin, y1), (xMax, y2));
        }

        public void SaveResultToFile(string filePath, double[,] A, double[] B, SolutionResult result)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                sw.WriteLine($"Метод: {result.MethodUsed}");
                sw.WriteLine($"Складність: {result.ComplexitySteps} операцій");
                sw.WriteLine("Корені:");
                for (int i = 0; i < result.X.Length; i++)
                    sw.WriteLine($"X[{i + 1}] = {result.X[i]:F4}");
            }
        }
    }
}