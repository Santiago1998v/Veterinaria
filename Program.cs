
Console.WriteLine("Bienvenido, ¿Cómo te llamas?");
string nombre = Console.ReadLine();
Console.WriteLine("Hola, " + nombre);

string especieMascota = "perro";   // "perro", "gato", "conejo", "reptil"
int edadMascota = 7;               // edad en años
double peso = 28.5;                // peso en kilogramos
bool tieneVacunasAlDia = false;
bool esSocio = true;
string motivoConsulta = "cirugia"; // "vacuna", "revision", "cirugia", "urgencia"

//Calculamos etapa del animal 

string etapaVida = edadMascota switch 
{
    0  => "Cachorro",
    1 or 2 or 3 => "Joven",
    4 or 5 or 6 or 8 => "Adulto",
    _ => "Senior"
};
string mascota = "Mascota: " + especieMascota +  " | " + etapaVida + " | " + peso + "K | " + tieneVacunasAlDia + " | " + esSocio + " | " + motivoConsulta;
Console.WriteLine(mascota);

//Calculamos necesidad de vacunas del animal

if (tieneVacunasAlDia == true && especieMascota == "perro" || especieMascota == "gato")
{
    Console.WriteLine("Vacunación al día");
}
else if (tieneVacunasAlDia == false && especieMascota == "perro" || especieMascota == "gato" ) 
{
    Console.WriteLine("Vacunación requerida");
}

else
{
    Console.WriteLine("Vacunación no aplica");
}

//Calculamos costo base de la consulta

double precioBase = 0;

switch (motivoConsulta)
{
    case "vacuna":
        precioBase = 3500;
        Console.WriteLine("Motivo: Vacuna | Precio: $3,500");
        break;

    case "revision":
        precioBase = 5000;
        Console.WriteLine("Motivo: Revision | Precio: $5,000");
        break;

    case "cirugia":
        precioBase = 28000;
        Console.WriteLine("Motivo: Cirugia | Precio :$28,000");
        break;

    case "urgencia":
        precioBase = 15000;
        Console.WriteLine("Motivo: Urgencia | Precio: $15,000");
        break;

    default:
        Console.WriteLine("No válido");
        break;
}


//Calculamos el descuento
double porcentajeDescuento = 0;

if (esSocio == true && peso > 25)
{
    porcentajeDescuento = 15.0;
} 
else if (esSocio == true && peso <= 25)
{
    porcentajeDescuento = 10.0;
}
else
{
    porcentajeDescuento = 0;
}

double valorDescuento = precioBase * (porcentajeDescuento / 100);
double costoFinal = precioBase - valorDescuento;

Console.WriteLine("Descuento: " + porcentajeDescuento + "%");
Console.WriteLine("Costo final: $" + costoFinal);

//Recomendaciones post consulta

if (motivoConsulta == "cirugia")
{
    if (etapaVida == "Senior")
    {
        Console.WriteLine("Reposo absoluto por 10 días, control post-operatorio obligatorio");
    }
    else 
    {
        Console.WriteLine("Reposo por 5 días, evitar ejercicio intenso");
    }
}
else if (motivoConsulta == "urgencia")
{
    if (tieneVacunasAlDia == false)
    {
        Console.WriteLine("Atender urgencia y programar vacunación inmediata");
    }
    else
    {
         Console.WriteLine("Seguimiento en 48 horas");
    }
}
else
{
    Console.WriteLine("Seguimiento en próxima consulta de rutina");
}
