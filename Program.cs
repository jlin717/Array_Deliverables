using System.Runtime.CompilerServices;

string orderItems = "Z901, N499, J111, Z2, Q0, X82, J7, M34, B12";
string[] products = orderItems.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
Array.Sort(products);

foreach (string product in products)
{
    if (product.StartsWith("Z") || product.StartsWith("J"))
    {
        Console.WriteLine(product);
    }
    else
    {
        Console.WriteLine(product + "\t- Pending");
    }
}