using System.Globalization;

const decimal saldoInicial = 100.00m;
const decimal precioPaquetico = 50.00m;
const int capacidadPaqueticoMb = 1000;

decimal saldoDisponible = saldoInicial;
int opcion;

do
{
    Console.WriteLine();
    Console.WriteLine($"Saldo disponible: {EnPesos(saldoDisponible)}");
    Console.WriteLine("1. Simular una recarga");
    Console.WriteLine("2. Simular la compra de un paquetico");
    Console.WriteLine("3. Estimar el consumo de Internet");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opción: ");

    string? entrada = Console.ReadLine();
    if (entrada is null)
    {
        break;
    }

    // TryParse asigna cero a opcion cuando la conversión falla.
    int.TryParse(entrada, out opcion);

    try
    {
        if (opcion == 1)
        {
            decimal montoRecarga = LeerDecimal("Monto en RD$ (ejemplo: 25.50): ",
                permitirCero: false, maximoDecimales: 2);
            decimal saldoPropuesto = saldoDisponible + montoRecarga;

            Console.WriteLine($"Monto de la recarga: {EnPesos(montoRecarga)}");
            Console.WriteLine($"Saldo después de la recarga: {EnPesos(saldoPropuesto)}");

            // El saldo cambia únicamente después de confirmar.
            if (LeerConfirmacion())
            {
                saldoDisponible = saldoPropuesto;
                Console.WriteLine($"Recarga simulada. Saldo actual: {EnPesos(saldoDisponible)}");
            }
            else
            {
                Console.WriteLine("Recarga cancelada.");
            }
        }
        else if (opcion == 2)
        {
            Console.WriteLine($"Capacidad del paquetico: {capacidadPaqueticoMb} MB");
            Console.WriteLine($"Precio del paquetico: {EnPesos(precioPaquetico)}");

            if (saldoDisponible < precioPaquetico)
            {
                Console.WriteLine("Saldo insuficiente para comprar el paquetico.");
            }
            else
            {
                decimal saldoPropuesto = saldoDisponible - precioPaquetico;
                Console.WriteLine($"Saldo después de la compra: {EnPesos(saldoPropuesto)}");

                if (LeerConfirmacion())
                {
                    saldoDisponible = saldoPropuesto;
                    Console.WriteLine($"Compra simulada. Saldo actual: {EnPesos(saldoDisponible)}");
                }
                else
                {
                    Console.WriteLine("Compra cancelada.");
                }
            }
        }
        else if (opcion == 3)
        {
            decimal datosDisponiblesMb = LeerDecimal("MB disponibles: ", permitirCero: true);
            decimal consumoDiarioMb = LeerDecimal("Consumo diario en MB: ", permitirCero: false);

            int cantidadDias;
            while (true)
            {
                Console.Write("Cantidad de días: ");
                if (int.TryParse(LeerEntrada(), out cantidadDias) && cantidadDias > 0)
                {
                    break;
                }

                Console.WriteLine("Introduzca un número entero mayor que cero.");
            }

            // La estimación usa los MB introducidos y conserva el saldo.
            decimal consumoEstimadoMb = consumoDiarioMb * cantidadDias;
            decimal diferenciaMb = datosDisponiblesMb - consumoEstimadoMb;
            Console.WriteLine($"Consumo total estimado: {EnMegabytes(consumoEstimadoMb)}");

            if (diferenciaMb > 0)
            {
                Console.WriteLine($"Sobrarían {EnMegabytes(diferenciaMb)}.");
            }
            else if (diferenciaMb < 0)
            {
                Console.WriteLine($"Faltarían {EnMegabytes(Math.Abs(diferenciaMb))}.");
            }
            else
            {
                Console.WriteLine("Los datos alcanzarían exactamente.");
            }
        }
        else if (opcion == 4)
        {
            Console.WriteLine("Gracias por usar la aplicación.");
        }
        else
        {
            Console.WriteLine("Opción inválida. Introduzca un número del 1 al 4.");
        }
    }
    catch (OverflowException)
    {
        Console.WriteLine("El resultado es demasiado grande. Pruebe con valores menores.");
    }
    catch (EndOfStreamException)
    {
        break;
    }
} while (opcion != 4);

static string LeerEntrada() => Console.ReadLine() ?? throw new EndOfStreamException();

static decimal LeerDecimal(string mensaje, bool permitirCero, int maximoDecimales = 28)
{
    while (true)
    {
        Console.Write(mensaje);
        string entrada = LeerEntrada().Trim();
        int separadorDecimal = entrada.IndexOf('.');
        bool precisionValida = separadorDecimal < 0 ||
            entrada.Length - separadorDecimal - 1 <= maximoDecimales;

        if (precisionValida &&
            decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out decimal valor) &&
            (valor > 0 || (permitirCero && valor == 0)))
        {
            return valor;
        }

        string minimo = permitirCero ? "cero o mayor" : "mayor que cero";
        string precision = maximoDecimales == 2 ? " Use hasta dos decimales." : "";
        Console.WriteLine($"Introduzca un valor {minimo}, con punto decimal y sin separador de miles.{precision}");
    }
}

static bool LeerConfirmacion()
{
    while (true)
    {
        Console.Write("¿Desea continuar? (S/N): ");
        string confirmacion = LeerEntrada().Trim().ToUpperInvariant();

        if (confirmacion == "S" || confirmacion == "N")
        {
            return confirmacion == "S";
        }

        Console.WriteLine("Responda S para confirmar o N para cancelar.");
    }
}

static string EnPesos(decimal importe) =>
    "RD$" + importe.ToString("N2", CultureInfo.InvariantCulture);

static string EnMegabytes(decimal cantidad) =>
    cantidad.ToString("0.############################", CultureInfo.InvariantCulture) + " MB";
