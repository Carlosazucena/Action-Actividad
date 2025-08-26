

class Program
{
    static void Main()
    {

        Action<string> mostrarAlerta = mensaje =>
        {
            Console.WriteLine($"[ALERTA] {mensaje}");
        };

   
        string nombre = "";
        int edad = 15;

        ValidarDatos(nombre, edad, mostrarAlerta);
    }

    static void ValidarDatos(string nombre, int edad, Action<string> alerta)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            alerta("El espacio de nombre no debe estar vacio.");
        }

        if (edad < 18)
        {
            alerta("Debe tener 18 años");
        }

        if (!string.IsNullOrWhiteSpace(nombre) && edad >= 18)
        {
            Console.WriteLine("Datos válidos. Registro correcto.");
        }
    }
}

