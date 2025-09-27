using System;
using System.Numerics;

namespace Coding.Exercise
{
    public interface IDiscriminantStrategy
    {
        double CalculateDiscriminant(double a, double b, double c);
    }

    public class OrdinaryDiscriminantStrategy : IDiscriminantStrategy
    {
        public double CalculateDiscriminant(double a, double b, double c) {
            var result = Math.Pow(b, 2) - 4*a*c;
        
            return result;
        }
    }

    public class RealDiscriminantStrategy : IDiscriminantStrategy
    {
        public double CalculateDiscriminant(double a, double b, double c)
        {
            var result = Math.Pow(b, 2) - 4*a*c;
            
            return result < 0 ? Double.NaN : result;    
        }
    }

    public class QuadraticEquationSolver
    {
        private readonly IDiscriminantStrategy strategy;

        public QuadraticEquationSolver(IDiscriminantStrategy strategy)
        {
            this.strategy = strategy;
        }

        public Tuple<Complex, Complex> Solve(double a, double b, double c)
        {
            // todo
            var discriminant = strategy.CalculateDiscriminant(a, b, c);
            var sqrtDisc = Complex.Sqrt(new Complex(discriminant, 0));
      
            var twoA = 2 * a;
            var root1 = (-b + sqrtDisc) / twoA;
            var root2 = (-b - sqrtDisc) / twoA;
      
            return Tuple.Create(root1, root2);
        }
    }
}