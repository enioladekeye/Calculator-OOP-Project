using System; 
public class Primefactors
{   
    //instance variables
    private string number;
    private int num1;
    private int div = 2;
    private int intNum;
    private string factorList = "";
    public Primefactors(string num)
    {
        number = num;
    }
    public bool isInt(string intTest)
    {
        if (int.TryParse(intTest, out intNum))
        {
            num1 = intNum;
            return true;
        }
        else
        {
            return false;
        }
    }
    public string Factor()
    { 

        while (num1 > 1)
        {
            if( num1 % div == 0) 
            { 
                num1 = num1 / div; 
                factorList += div + " ";
            } 
            else 
            { 
                div ++;
            } 
        }

        return factorList;
    } 
} 