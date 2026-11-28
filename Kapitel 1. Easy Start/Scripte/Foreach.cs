
// Foreach ( "Für jedes element" in einer Liste, Array oder Collection wird eine Aktion ausgeführt )


int[] zahlen= [10, 20, 30, 40, 50];
int result = 0;

foreach (var i in zahlen)
{
    WriteLine(i);
}
WriteLine($"Summe: {result}");

// For
var counter = 0;
for (var i=0; i < zahlen.Length; i++)
{
    counter += zahlen[i]; 
}

WriteLine($"Summe: {counter}");





string asciiArt = """""""""
                                                                   
                                                                   
                  mm    mm            mmmm      mmmm               
                  ##    ##            ""##      ""##               
                  ##    ##   m####m     ##        ##       m####m  
                  ########  ##mmmm##    ##        ##      ##"  "## 
                  ##    ##  ##""""""    ##        ##      ##    ## 
                  ##    ##  "##mmmm#    ##mmm     ##mmm   "##mm##" 
                  ""    ""    """""      """"      """"     """"   
                                                                   
                                                                                      
                                                                   
                  """"""""";


Console.WriteLine(asciiArt);

for
(
    int i = 0;
    i <= 1;
    i++
)
{
    Console.WriteLine("Hello");
}

List<string> test =
[
    """""""""
                                                     
                                                     
    mm    mm            mmmm      mmmm               
    ##    ##            ""##      ""##               
    ##    ##   m####m     ##        ##       m####m  
    ########  ##mmmm##    ##        ##      ##"  "## 
    ##    ##  ##""""""    ##        ##      ##    ## 
    ##    ##  "##mmmm#    ##mmm     ##mmm   "##mm##" 
    ""    ""    """""      """"      """"     """"   
                                                     
                                                                        
                                                     
    """""""""
];

for (int i = 0; i < test.Count; i++)
{
    Console.WriteLine(test[i]);
}



List<string> asciiArt1 =
[
    """""""""
                                                     
                                                     
    mm    mm            mmmm      mmmm               
    ##    ##            ""##      ""##               
    ##    ##   m####m     ##        ##       m####m  
    ########  ##mmmm##    ##        ##      ##"  "## 
    ##    ##  ##""""""    ##        ##      ##    ## 
    ##    ##  "##mmmm#    ##mmm     ##mmm   "##mm##" 
    ""    ""    """""      """"      """"     """"   
                                                     
                                                                        
                                                     
    """""""""
];

// Textfarbe für die Konsole setzen
Console.ForegroundColor = ConsoleColor.Cyan;

for (int i = 0; i < asciiArt1.Count; i++)
{
    Console.WriteLine(asciiArt1[i]);

    // Pause in Millisekunden (200 ms = 0,2 Sekunden)
    Thread.Sleep(200);
}

// Farbe wieder auf den Standard zurücksetzen
Console.ResetColor();



List<string> asciiArt3 =
[
    """""""""
                                                     
                                                     
    mm    mm            mmmm      mmmm               
    ##    ##            ""##      ""##               
    ##    ##   m####m     ##        ##       m####m  
    ########  ##mmmm##    ##        ##      ##"  "## 
    ##    ##  ##""""""    ##        ##      ##    ## 
    ##    ##  "##mmmm#    ##mmm     ##mmm   "##mm##" 
    ""    ""    """""      """"      """"     """"   
                                                     
                                                                        
                                                     
    """""""""
];

List<ConsoleColor> farben =
[
    ConsoleColor.DarkBlue,
    ConsoleColor.Blue,
    ConsoleColor.Cyan,
    ConsoleColor.Green,
    ConsoleColor.Yellow
];

for (int i = 0; i < asciiArt3.Count; i++)
{
    // Wählt die passende Farbe für die aktuelle Zeile
    Console.ForegroundColor = farben[i % farben.Count];

    Console.WriteLine(asciiArt3[i]);
    Thread.Sleep(200);
}

Console.ResetColor();


string[] zeilen = asciiArt.Split('\n');

List<ConsoleColor> farben2 =
[
    ConsoleColor.DarkBlue,
    ConsoleColor.Blue,
    ConsoleColor.Cyan,
    ConsoleColor.Green,
    ConsoleColor.Yellow
];

for (int i = 0; i < zeilen.Length; i++)
{
    Console.ForegroundColor = farben2[i % farben2.Count];

    Console.WriteLine(zeilen[i]);

    Thread.Sleep(200);
}

Console.ResetColor();

foreach (char zeichen in asciiArt)
{
    Console.Write(zeichen);
    Thread.Sleep(10);
}



//Tippspiel V1
int rdn = Random.Shared.Next(1, 11);
WriteLine(rdn);//DebugMode
while (true)
{
    var userinput = Ask("Bitt geben sie ihren Tipp ab.(1-10)");
    int.TryParse(userinput, out var result_userinput);
    WriteLine(result_userinput!=rdn ? $"Leider Falsch.Ihre Eingabe war: {result_userinput}" : $"Sie haben Gewonnen! Die Zahl war {rdn}");
    if (result_userinput == rdn)
    {
        var Asking = Ask("Zum Beenden bitte ENTER Drücken. Für eine Neue Runde :Jede beliebige Taste außer ENTER.");
        if(Asking==""){break;}
        
    }

}

//Tippspiel V2
var rdm = Random.Shared.Next(1, 11);

while (true)
{
    var userinput = Ask("Bitte gib deinen Tipp ab (1-10): ");

    if (!int.TryParse(userinput, out var tipp))
    {
        WriteLine("Bitte eine gültige Zahl eingeben.");
        continue;
    }

    bool gewonnen = tipp == rdm;

    WriteLine(gewonnen
        ? $"Gewonnen! Die Zahl war {rdm}."
        : $"Leider falsch! Deine Eingabe war {tipp}.");

    if (tipp == rdn)
    {
        var antwort = Ask("ENTER = Beenden | Text + ENTER = Neue Runde: ");

        if (antwort == "")
        {
            break;
        }

        rdn = Random.Shared.Next(1, 11);
    }
}




