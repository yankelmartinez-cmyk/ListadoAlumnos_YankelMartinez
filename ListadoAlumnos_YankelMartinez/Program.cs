using ListadoAlumnos_YankelMartinez;

List<Alumno> alumnos = new List<Alumno>();

Alumno alumno1 = new Alumno
{
    Nombre = "Yankel",
    Apellido = "Martinez",
    FechaNacimiento = new DateTime(2007, 03, 01),
    Nota = 100.0
};

Alumno alumno2 = new Alumno
{
    Nombre = "Homero",
    Apellido = "Simpson",
    FechaNacimiento = new DateTime(1956, 05, 12),
    Nota = 60.9
};

Alumno alumno3 = new Alumno
{
    Nombre = "Bart",
    Apellido = "Simpson",
    FechaNacimiento = new DateTime(1979, 02, 23),
    Nota = 40.3
};

Alumno alumno4 = new Alumno
{
    Nombre = "Martin",
    Apellido = "Prince",
    FechaNacimiento = new DateTime(1980, 07, 15),
    Nota = 100.0
};

Alumno alumno5 = new Alumno
{
    Nombre = "Ben",
    Apellido = "Tennyson",
    FechaNacimiento = new DateTime(1995, 12, 27),
    Nota = 85.5
};

Alumno alumno6 = new Alumno
{
    Nombre = "Timmy",
    Apellido = "Turner",
    FechaNacimiento = new DateTime(1992, 03, 21),
    Nota = 70.4
};

Alumno alumno7 = new Alumno
{
    Nombre = "Milhouse",
    Apellido = "Van Houten",
    FechaNacimiento = new DateTime(1979, 07, 01),
    Nota = 75.25
};

Alumno alumno8 = new Alumno
{
    Nombre = "Jimmy",
    Apellido = "Neutron",
    FechaNacimiento = new DateTime(1991, 03, 14),
    Nota = 98.88
};

alumnos.Add(alumno1);
alumnos.Add(alumno2);
alumnos.Add(alumno3);
alumnos.Add(alumno4);
alumnos.Add(alumno5);
alumnos.Add(alumno6);
alumnos.Add(alumno7);
alumnos.Add(alumno8);

// mostrar todos
Console.WriteLine("===== LISTA COMPLETA DE ALUMNOS =====\n");
foreach (var alumno in alumnos)
{
    Console.WriteLine($"| Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha de nacimiento: {alumno.FechaNacimiento:dd/MM/yyyy} | Nota: {alumno.Nota} |\n");
}

// filtro por apellido
string filtroApellido = "Simpson";
List<Alumno> alumnosPorApellido = alumnos.Where(x => x.Apellido == filtroApellido).ToList();

Console.WriteLine($"===== FILTRO POR APELLIDO: {filtroApellido} =====\n");
if (!alumnosPorApellido.Any())
{
    Console.WriteLine($"No se encontraron alumnos con el apellido: {filtroApellido}\n");
}
else
{
    foreach (var alumno in alumnosPorApellido)
    {
        Console.WriteLine($"| Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha de nacimiento: {alumno.FechaNacimiento:dd/MM/yyyy} | Nota: {alumno.Nota} |\n");
    }
}

// filtro por fecha de nacimiento (nacidos después del 01/01/1990)
DateTime filtroFecha = new DateTime(1990, 01, 01);
List<Alumno> alumnosPorFecha = alumnos.Where(x => x.FechaNacimiento > filtroFecha).ToList();

Console.WriteLine($"===== FILTRO POR FECHA DE NACIMIENTO (nacidos después del {filtroFecha:dd/MM/yyyy}) =====\n");
if (!alumnosPorFecha.Any())
{
    Console.WriteLine($"No se encontraron alumnos nacidos después de {filtroFecha:dd/MM/yyyy}\n");
}
else
{
    foreach (var alumno in alumnosPorFecha)
    {
        Console.WriteLine($"| Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Fecha de nacimiento: {alumno.FechaNacimiento:dd/MM/yyyy} | Nota: {alumno.Nota} |\n");
    }
}

// Filtro por nota (aprobados >= 60)
double filtroNota = 60.0;
List<Alumno> alumnosAprobados = alumnos.Where(x => x.Nota >= filtroNota).ToList();
List<Alumno> alumnosReprobados = alumnos.Where(x => x.Nota < filtroNota).ToList();

Console.WriteLine($"===== APROBADOS (nota >= {filtroNota}) =====\n");
foreach (var alumno in alumnosAprobados)
{
    Console.WriteLine($"| Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Nota: {alumno.Nota} |  Aprobado |\n");
}

Console.WriteLine($"===== REPROBADOS (nota < {filtroNota}) =====\n");
foreach (var alumno in alumnosReprobados)
{
    Console.WriteLine($"| Nombre: {alumno.Nombre} | Apellido: {alumno.Apellido} | Nota: {alumno.Nota} |  Reprobado |\n");
}

// Promedio de notas
double sumatoria = 0;
foreach (var alumno in alumnos)
{
    sumatoria = sumatoria + alumno.Nota;
}
double promedioConFor = sumatoria / alumnos.Count;
Console.WriteLine($"===== PROMEDIO DE NOTAS =====\n");
Console.WriteLine($"Promedio (usando foreach): {promedioConFor:F2}\n");

double promedioConLinq = alumnos.Average(x => x.Nota);
Console.WriteLine($"Promedio (usando Average): {promedioConLinq:F2}\n");