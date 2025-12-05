using System;
class extractValues
{
    delegate bool DelegateCondition(int n, int a = 2);
    static bool ConditionFunctionGreater(int n, int a = 2)
    {
        return n>a;
    }
    static bool ConditionFunctionMultiple(int n, int a = 2)
    {
        return n%a==0;
    }
    static int[] ExtractValues(int[] values, DelegateCondition condition/*condizione dinamica con funzione delegata*/)
    {
        int tot = 0;
        foreach(int val in values)
        {
            if(condition(val)/*condizione dinamica con funzione delegata*/)
            {
                tot++;
            }
        }
        int[] ret = new int[tot];
        for(int i = 0, j = 0;i<values.Length && j<ret.Length;i++)
        {
            if(condition(values[i])/*condizione dinamica con funzione delegata*/)
            {
                ret[j++] = values[i];
            }
        }
        return ret;
    }
    static void Main(string[] args)
    {
        DelegateCondition conditionVariable = ConditionFunctionGreater;
        int[] array = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
        Console.WriteLine($"{String.Join(" - ", array)}\t->\t{String.Join(" - ", ExtractValues(array, conditionVariable))}");
    }
}