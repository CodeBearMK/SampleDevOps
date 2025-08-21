using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SampleTest;

[TestClass]
public class CalculatorTests
{
    [TestMethod]
    [ExpectedException(typeof(DivideByZeroException))]
    public void PrintMessage_Test()
    {
        Calculator calculator = new Calculator();
        double actualAnswer = calculator.Divide(4, 0);
    }
}