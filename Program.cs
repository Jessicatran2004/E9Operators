Console.WriteLine("Give me a number of seconds");
int totalseconds = int.Parse(Console.ReadLine());

int days = totalseconds / 86400;
int reaminingfromdays = totalseconds % 86400;

    
int hours = reaminingfromdays / 3600;
int reaminingfromhours = totalseconds % 3600;


int minutes = reaminingfromhours / 60;
int reaminingfromminutes = reaminingfromhours % 60;

int seconds = reaminingfromminutes % 60;


Console.WriteLine($"{days} days");
Console.WriteLine($"{hours}  hours");
Console.WriteLine($"{minutes} minutes");
Console.WriteLine($"{seconds} seconds");

Console.WriteLine($"Combined format:{days}.{hours}.{minutes}.{seconds}");

double totalDays = totalseconds / 86400.0;
Console.WriteLine($"Total days: {totalDays}");