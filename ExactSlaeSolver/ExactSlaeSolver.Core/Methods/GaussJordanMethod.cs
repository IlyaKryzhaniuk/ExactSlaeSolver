
using ExactSlaeSolver.Core.Models;

namespace ExactSlaeSolver.Core.Methods
{
    public class GaussJordanMethod : BaseSlaeMethod
    {
        public override string Name => "Метод Жордана-Гаусса";

        public override SolutionResult Solve(double[,] matrix, double[] vector)
        {
            operationsCount = 0;
            int n = vector.Length;
            CloneData(matrix, vector, out double[,] A, out double[] B);

            for (int i = 0; i < n; i++)
            {
                if (Math.Abs(A[i, i]) < 1e-10) throw new DegenerateMatrixException();

                double pivot = A[i, i];
                for (int j = 0; j < n; j++) A[i, j] /= pivot;
                B[i] /= pivot;
                operationsCount += n + 1;

                for (int k = 0; k < n; k++)
                {
                    if (k != i)
                    {
                        double factor = A[k, i];
                        for (int j = 0; j < n; j++) A[k, j] -= factor * A[i, j];
                        B[k] -= factor * B[i];
                        operationsCount += (n * 2) + 2;
                    }
                }
            }

            return new SolutionResult { X = B, ComplexitySteps = operationsCount, MethodUsed = Name, IsSuccess = true };
        }
    }
}