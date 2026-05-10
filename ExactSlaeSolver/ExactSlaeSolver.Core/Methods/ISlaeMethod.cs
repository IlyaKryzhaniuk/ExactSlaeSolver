
using ExactSlaeSolver.Core.Models;

namespace ExactSlaeSolver.Core.Methods
{
    public interface ISlaeMethod
    {
        string Name { get; }
        SolutionResult Solve(double[,] matrix, double[] vector);
    }

    public abstract class BaseSlaeMethod : ISlaeMethod
    {
        public abstract string Name { get; }
        protected int operationsCount = 0;

        public abstract SolutionResult Solve(double[,] matrix, double[] vector);

        protected void CloneData(double[,] matrix, double[] vector, out double[,] m, out double[] v)
        {
            int n = vector.Length;
            m = new double[n, n];
            v = new double[n];
            Array.Copy(matrix, m, matrix.Length);
            Array.Copy(vector, v, vector.Length);
        }
    }
}