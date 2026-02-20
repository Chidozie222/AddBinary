namespace LeetCodeTest;

class Program
{
    static int ConvertToBase10(string n)
    {
        int Base10 = 0;
        for (int i = 0; i < n.Length; i++)
        {
            double num = double.Parse(n[i].ToString());
            double power = n.Length - i - 1;
            double convert = Math.Pow(2, power);
            double d = convert * num;
            Base10 += (int)d;
        } 
        return Base10;
    }

    static string ConvertToBase2(int n)
    {
        string Base2 = "";
        string digitOpp = "";
        while (n != 0) {
            int digit = n % 2;
            digitOpp += digit;
            n /= 2;
        }

        for (int i = digitOpp.Length - 1; i >= 0; i--)
        {
            Base2 += digitOpp[i];
        }
        return Base2;
    }
    
    static string AddBinary(string a, string b)
    {
        if (a.Length >= 1 || b.Length <= 10000)
        {
            int x = 0;
            int y = 0;
            int sum;
            string digit;
            x = ConvertToBase10(a);
            y = ConvertToBase10(b);
            sum = x + y;
            digit = ConvertToBase2(sum);
            return digit;
        }
        return string.Empty;
    }
    static void Main(string[] args)
    {
        Console.WriteLine(AddBinary("11", "1"));
        Console.WriteLine(AddBinary("1001", "10101"));
        Console.WriteLine(AddBinary("10011101", "101001101"));
    }
}