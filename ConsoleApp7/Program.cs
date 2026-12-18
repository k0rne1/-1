int num = Convert.ToInt32(Console.ReadLine());
if (num>0)
{
    Console.WriteLine(num + " +");
}
else if (num < 0)
{
    Console.WriteLine(num + " -");
}
else
{
    Console.WriteLine(num+" 0");
}
if (num % 2 == 0)
{
    Console.WriteLine(num + " Chet");
}
else
{
    Console.WriteLine(num + " Ne_Chet");
}