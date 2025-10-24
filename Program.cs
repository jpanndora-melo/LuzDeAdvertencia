bool t, p,r, w;


Console.WriteLine("--- Simulador de Luz de Advertência ---");
Console.WriteLine("Informe o estado dos sensores: [A]tivado,[outro] [D]esativado\n");
Console.Write("Sensor de temperatura...: ");t = Console.ReadLine().ToUpper() == "A";
Console.Write("Sensor de pressão.......: ");p = Console.ReadLine().ToUpper() == "A";
Console.Write("Sensor de rotação.......: ");r = Console.ReadLine().ToUpper() == "A";
w = t && (p || !r);

string resultado;
if (w)
    resultado = "ATIVADA";
else
    resultado = "DESATIVADA";

Console.WriteLine($"\nA luz de advertência estará {(w ? "ATIVADA" : "DESATIVADA")}.");
Console.WriteLine();
