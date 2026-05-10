
using ExactSlaeSolver.Core.Models;

namespace ExactSlaeSolver.Core.Methods
{
    public class MatrixMethod : BaseSlaeMethod
    {
        public override string Name => "Матричний метод";

        public override SolutionResult Solve(double[,] matrix, double[] vector)
        {
            operationsCount = 0;
            int n = vector.Length;
            double det = Determinant(matrix);
            
            if (Math.Abs(det) < 1e-10) throw new DegenerateMatrixException();

            double[,] inverse = InverseMatrix(matrix, det);
            double[] X = new double[n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    X[i] += inverse[i, j] * vector[j];
                    operationsCount += 2;
                }
            }

            return new SolutionResult { X = X, ComplexitySteps = operationsCount, MethodUsed = Name, IsSuccess = true };
        }

        private double Determinant(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double[,] A = (double[,])matrix.Clone();
            double det = 1;
            for (int i = 0; i < n; i++)
            {
                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(A[i, i]) < 1e-10) return 0;
                    double factor = A[k, i] / A[i, i];
                    for (int j = i; j < n; j++) A[k, j] -= factor * A[i, j];
                }
                det *= A[i, i];
            }
            return det;
        }

        private double[,] InverseMatrix(double[,] matrix, double det)
        {
            int n = matrix.GetLength(0);
            double[,] result = new double[n, n];
            for (int i = 0; i < n; i++) result[i, i] = 1;
            
            double[,] A = (double[,])matrix.Clone();
            for (int i = 0; i < n; i++)
            {
                double pivot = A[i, i];
                for (int j = 0; j < n; j++) { A[i, j] /= pivot; result[i, j] /= pivot; operationsCount += 2; }
                for (int k = 0; k < n; k++)
                {
                    if (k != i)
                    {
                        double factor = A[k, i];
                        for (int j = 0; j < n; j++) { A[k, j] -= factor * A[i, j]; result[k, j] -= factor * result[i, j]; operationsCount += 4; }
                    }
                }
            }
            return result;
        }
    }
}