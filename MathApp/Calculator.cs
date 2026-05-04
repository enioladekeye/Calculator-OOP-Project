using System; 
public class Calculator
{
    /* instance variables */
    private double num1;
    private double num2;
    public double solution;
    private double doubleNum;


    public double Calculate(string firstVal, string sign, string secondVal)
    {

        if (isDouble(firstVal) & isDouble(secondVal))
        {
            if (sign == "+")
            {
                solution = num1 + num2;
            }
            else if (sign == "-")
            {
                solution = num1 - num2;
            }
            else if (sign == "*")
            {
                solution = num1 * num2;
            }
            else if (sign == "/")
            {
                solution = num1 / num2;
            } 

        }

        return solution;
    }

    public bool isDouble(string doubleTest)
    {
        if (Double.TryParse(doubleTest, out doubleNum))
        {
            if (num1 <= 0)
            {
                num1 = doubleNum;
                
            }
            else
            {
                num2 = doubleNum;
            }

            return true;
        }
        else
        {
            return false;
        }
    }

    /*a bunch of if statements i suppose? 
    each of the functions should return an answer*/

    public double Add()
    {
        solution = num1 + num2;
        return solution;
    }
     public double Subtract()
     {
        solution = num1 - num2;
        return solution;
     }
     public double Multiply()
     {
        solution = num1 * num2;
        return solution;
     }
      public double Divide()
     {
        solution = num1 / num2;
        return solution;

     }


   
}   

