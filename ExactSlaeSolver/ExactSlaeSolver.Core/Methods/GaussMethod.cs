
using ExactSlaeSolver.Core.Models;

namespace ExactSlaeSolver.Core.Methods
{
    public class GaussMethod : BaseSlaeMethod
    {
        public override string Name => "Класичний метод Гаусса";

        public override SolutionResult Solve(double[,] matrix, double[] vector)
        {
            operationsCount = 0;
            int n = vector.Length;
            CloneData(matrix, vector, out double[,] A, out double[] B);
            
            for (int i = 0; i < n; i++)
            {
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(A[k, i]) > Math.Abs(A[maxRow, i])) maxRow = k;
                    operationsCount++;
                }

                for (int k = i; k < n; k++)
                {
                    double tmp = A[maxRow, k];
                    A[maxRow, k] = A[i, k];
                    A[i, k] = tmp;
                }
                double tmpB = B[maxRow]; B[maxRow] = B[i]; B[i] = tmpB;

                if (Math.Abs(A[i, i]) < 1e-10)
                    throw new DegenerateMatrixException();

                for (int k = i + 1; k < n; k++)
                {
                    double factor = A[k, i] / A[i, i];
                    operationsCount++; 
                    for (int j = i; j < n; j++)
                    {
                        A[k, j] -= factor * A[i, j];
                        operationsCount += 2; 
                    }
                    B[k] -= factor * B[i];
                    operationsCount += 2;
                }
            }
            
            double[] X = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                {
                    sum += A[i, j] * X[j];
                    operationsCount += 2;
                }
                X[i] = (B[i] - sum) / A[i, i];
                operationsCount += 2;
            }

            return new SolutionResult { X = X, ComplexitySteps = operationsCount, MethodUsed = Name, IsSuccess = true };
        }
    }
}