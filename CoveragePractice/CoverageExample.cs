public class CoverageExample
{
    public static int Func(int a, int b, int c)
    {
        if (a >= 5)
        {
            if (b < 0)
            {
                if (c == 0 || c == 10)
                {
                    return 1; 
                }
                else
                {
                    return 2; 
                }
            }
            else if (b > 5)
            {
                return 3; 
            }
            else
            {
                return 4; 
            }
        }
        else
        {
            return 5;
        }
    }
}
