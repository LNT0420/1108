// See https://aka.ms/new-console-template for more information
public class Solution
{
    public string DefangIPaddr(string address)
    {
        string result = "";
        for (int i = 0; i < address.Length; i++)
        {
            if (address[i] == '.')
            {
                result = result + "[.]";
            }
            else
            {
                result += address[i].ToString();
            }
        }
        return result;
    }
}