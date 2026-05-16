string estaMovendoTexto, deveriaTexto;
bool estaMovendo, deveria;

Console.ForegroundColor = ConsoleColor.DarkBlue;
Console.WriteLine("--- Fluxograma da Engenharia ---");
Console.ResetColor();


Console.Write("O objeto está se movendo (S/N)? ");
estaMovendoTexto = Console.ReadLine()!;


Console.Write("Deveria? ");
deveriaTexto = Console.ReadLine()!;


estaMovendo = estaMovendoTexto.ToUpper().Substring(0,1) == "S" 
           || estaMovendoTexto.ToUpper().Substring(0,1) == "Y";


deveria = deveriaTexto.ToUpper().Substring(0,1) == "S" 
       || deveriaTexto.ToUpper().Substring(0,1) == "Y";


if (estaMovendo && !deveria)
{
    Console.WriteLine("Use Silver Tape.");
}
else if (!estaMovendo && deveria)
{
    Console.WriteLine("Use WD-40.");
}
else 
{
    Console.WriteLine("Ótimo");
}



/*
Opção inicial


if (estaMovendo)
{
    if (deveria)
    {
        Console.WriteLine("Ótimo");
    }
    else
    {
        Console.WriteLine("Use Silver Tape.");
    }
}
else
{
    if (deveria)
    {
        Console.WriteLine("Use WD-40.");
    }
    else
    {
        Console.WriteLine("Ótimo");
    }
}
*/