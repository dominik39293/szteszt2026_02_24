using PowerCalc;

namespace PowerCalcAndTest;

[TestClass]
public sealed class PowerCalculatorTests
{
    private PowerCalculator calc;
    [TestInitialize]
    public void Initialize()
    {
        calc = new PowerCalculator();
    }
    
    [TestMethod]
    public void TestPositiveExponent()
    {
        Assert.AreEqual(8, calc.CalculatePower(2, 3));
    }

    [TestMethod]
    public void TestZeroExponent()
    {
        Assert.AreEqual(1, calc.CalculatePower(5, 0));
    }

    [TestMethod]
    public void TestNegativeExponent()
    {
        Assert.AreEqual(.25, calc.CalculatePower(2, -2));
    }

    [TestMethod]
    public void TestZeroBasePositiveExponent()
    {
        Assert.AreEqual(0, calc.CalculatePower(0, 5));
    }

    [TestMethod]
    public void TestZeroBaseZeroExponent()
    {
        Assert.AreEqual(1, calc.CalculatePower(0, 0));
    }

    [TestMethod]
    public void TestOneBaseAnyExponent()
    {
        Assert.AreEqual(1, calc.CalculatePower(1, 100));
    }
    
    [TestMethod]
    public void TestNegativeBaseEvenExponent()
    {
        Assert.AreEqual(81, calc.CalculatePower((-3), 4));
    }

    [TestMethod]
    public void TestNegativeBaseOddExponent()
    {
        Assert.AreEqual(-8, calc.CalculatePower((-2), 3));
    }

    [TestMethod]
    public void TestNegativeBaseNegativeExponent()
    {
        Assert.AreEqual(.25,  calc.CalculatePower((-2), -2));
    }
}