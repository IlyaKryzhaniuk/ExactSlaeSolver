
namespace ExactSlaeSolver.Core.Models
{
    public class SolutionResult
    {
        public double[] X { get; set; }
        public int ComplexitySteps { get; set; }
        public string MethodUsed { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class DegenerateMatrixException : Exception
    {
        public DegenerateMatrixException() : base("Матриця є виродженою (детермінант дорівнює нулю). Розв'язок неможливий.") { }
    }

    public class NoSolutionException : Exception
    {
        public NoSolutionException() : base("Система не має розв'язків.") { }
    }

    public class InfiniteSolutionsException : Exception
    {
        public InfiniteSolutionsException() : base("Система має нескінченну кількість розв'язків.") { }
    }
}