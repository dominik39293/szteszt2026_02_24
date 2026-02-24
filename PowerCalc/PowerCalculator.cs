namespace PowerCalc;

public class PowerCalculator
{
    public double CalculatePower(int alap, int hatvany)
    {
        if (hatvany == 0 || alap == 1)
        {
            return 1;
        }
        var num = alap;
        for (var i = 1; i < Math.Abs(hatvany); i++)
        {
            num *= alap;
        }

        return hatvany > 0 ? num : (1.0 / num);
    }
    
    static void Main(string[] args)
    {
        Console.Write("Add meg az első számot: ");
        var alap = Convert.ToInt32(Console.ReadLine());
        Console.Write("Add meg a hatványt: ");
        var hatv = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Az eredmény: {new PowerCalculator().CalculatePower(alap, hatv)}");
    }
}