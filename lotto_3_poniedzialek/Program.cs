
Console.WriteLine("Hello, World!");
Random random = new Random();

var liczba = 6; // typ rozpoznany po pierwszym uzyciu 
int liczbawylosowana = random.Next(1, 50);
int liczbawylosowana2 = random.Next(50);
//przeciążenie metody next  --->  przeciazenie metody to ta sama nazwa rozna liczba lub typ parametrow
Console.WriteLine(liczbawylosowana);

Console.WriteLine("Podaj liczbę");
int liczbawpisywana = int.Parse(Console.ReadLine());
//konwercja string na int 
if (liczbawpisywana == liczbawylosowana)
{
    Console.WriteLine("Trafione");


}
else
{
    Console.WriteLine("Spróbuj jeszcze raz");
}

Console.ReadLine();