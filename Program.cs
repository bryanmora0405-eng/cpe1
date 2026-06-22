using System;

namespace AgendaTurnosClinica
{
    public struct DatosContacto
    {
        public string Telefono;
        public string Correo;
        public string Direccion;

        public DatosContacto(string telefono, string correo, string direccion)
        {
            Telefono = telefono;
            Correo = correo;
            Direccion = direccion;
        }
    }

    public struct HorarioTurno
    {
        public string Dia;
        public string Hora;

        public HorarioTurno(string dia, string hora)
        {
            Dia = dia;
            Hora = hora;
        }
    }

    public abstract class Persona
    {
        public string Cedula { get; set; }
        public string Nombres { get; set; }
        public int Edad { get; set; }
        public DatosContacto Contacto { get; set; }

        protected Persona(string cedula, string nombres, int edad, DatosContacto contacto)
        {
            Cedula = cedula;
            Nombres = nombres;
            Edad = edad;
            Contacto = contacto;
        }

        public abstract void MostrarInformacion();
    }

    public class Paciente : Persona
    {
        public string MotivoConsulta { get; set; }

        public Paciente(string cedula, string nombres, int edad, DatosContacto contacto, string motivoConsulta)
            : base(cedula, nombres, edad, contacto)
        {
            MotivoConsulta = motivoConsulta;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"Cedula: {Cedula} | Nombre: {Nombres} | Edad: {Edad} | Telefono: {Contacto.Telefono} | Motivo: {MotivoConsulta}");
        }
    }

    public class Turno
    {
        public int Codigo { get; set; }
        public Paciente Paciente { get; set; }
        public HorarioTurno Horario { get; set; }
        public string Especialidad { get; set; }
        public string Medico { get; set; }
        public string Estado { get; set; }

        public Turno(int codigo, Paciente paciente, HorarioTurno horario, string especialidad, string medico)
        {
            Codigo = codigo;
            Paciente = paciente;
            Horario = horario;
            Especialidad = especialidad;
            Medico = medico;
            Estado = "Agendado";
        }

        public void MostrarTurno()
        {
            Console.WriteLine($"Codigo: {Codigo} | Paciente: {Paciente.Nombres} | Cedula: {Paciente.Cedula} | Dia: {Horario.Dia} | Hora: {Horario.Hora} | Especialidad: {Especialidad} | Medico: {Medico} | Estado: {Estado}");
        }
    }

    public class ClinicaAgenda
    {
        private Paciente[] pacientes;
        private Turno[] turnos;
        private string[,] matrizHorarios;
        private int totalPacientes;
        private int totalTurnos;
        private readonly string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes" };
        private readonly string[] horas = { "08:00", "09:00", "10:00", "11:00", "14:00", "15:00" };

        public ClinicaAgenda(int capacidad)
        {
            pacientes = new Paciente[capacidad];
            turnos = new Turno[capacidad];
            matrizHorarios = new string[dias.Length, horas.Length];
            totalPacientes = 0;
            totalTurnos = 0;

            for (int i = 0; i < dias.Length; i++)
            {
                for (int j = 0; j < horas.Length; j++)
                {
                    matrizHorarios[i, j] = "Disponible";
                }
            }
        }

        public bool RegistrarPaciente(Paciente paciente)
        {
            if (totalPacientes >= pacientes.Length)
            {
                Console.WriteLine("No se pueden registrar mas pacientes. Capacidad llena.");
                return false;
            }

            if (BuscarPaciente(paciente.Cedula) != null)
            {
                Console.WriteLine("Ya existe un paciente con esa cedula.");
                return false;
            }

            pacientes[totalPacientes] = paciente;
            totalPacientes++;
            Console.WriteLine("Paciente registrado correctamente.");
            return true;
        }

        public Paciente BuscarPaciente(string cedula)
        {
            for (int i = 0; i < totalPacientes; i++)
            {
                if (pacientes[i].Cedula == cedula)
                {
                    return pacientes[i];
                }
            }
            return null;
        }

        public void ListarPacientes()
        {
            Console.WriteLine("\n--- LISTADO DE PACIENTES ---");
            if (totalPacientes == 0)
            {
                Console.WriteLine("No existen pacientes registrados.");
                return;
            }

            for (int i = 0; i < totalPacientes; i++)
            {
                pacientes[i].MostrarInformacion();
            }
        }

        public bool RegistrarTurno(string cedula, string dia, string hora, string especialidad, string medico)
        {
            Paciente paciente = BuscarPaciente(cedula);
            if (paciente == null)
            {
                Console.WriteLine("No existe un paciente con la cedula ingresada.");
                return false;
            }

            int indiceDia = ObtenerIndice(dias, dia);
            int indiceHora = ObtenerIndice(horas, hora);

            if (indiceDia == -1 || indiceHora == -1)
            {
                Console.WriteLine("Dia u hora no validos.");
                return false;
            }

            if (matrizHorarios[indiceDia, indiceHora] != "Disponible")
            {
                Console.WriteLine("Ese horario ya esta ocupado.");
                return false;
            }

            if (totalTurnos >= turnos.Length)
            {
                Console.WriteLine("No se pueden registrar mas turnos. Capacidad llena.");
                return false;
            }

            Turno nuevoTurno = new Turno(totalTurnos + 1, paciente, new HorarioTurno(dia, hora), especialidad, medico);
            turnos[totalTurnos] = nuevoTurno;
            totalTurnos++;
            matrizHorarios[indiceDia, indiceHora] = paciente.Nombres;
            Console.WriteLine("Turno registrado correctamente.");
            return true;
        }

        public void ListarTurnos()
        {
            Console.WriteLine("\n--- LISTADO DE TURNOS ---");
            if (totalTurnos == 0)
            {
                Console.WriteLine("No existen turnos registrados.");
                return;
            }

            for (int i = 0; i < totalTurnos; i++)
            {
                turnos[i].MostrarTurno();
            }
        }

        public void BuscarTurnosPorCedula(string cedula)
        {
            Console.WriteLine("\n--- BUSQUEDA DE TURNOS POR CEDULA ---");
            bool encontrado = false;
            for (int i = 0; i < totalTurnos; i++)
            {
                if (turnos[i].Paciente.Cedula == cedula)
                {
                    turnos[i].MostrarTurno();
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No se encontraron turnos para la cedula ingresada.");
            }
        }

        public void MostrarMatrizHorarios()
        {
            Console.WriteLine("\n--- MATRIZ DE HORARIOS DE LA CLINICA ---");
            Console.Write("Dia/Hora\t");
            for (int j = 0; j < horas.Length; j++)
            {
                Console.Write(horas[j] + "\t");
            }
            Console.WriteLine();

            for (int i = 0; i < dias.Length; i++)
            {
                Console.Write(dias[i] + "\t");
                for (int j = 0; j < horas.Length; j++)
                {
                    Console.Write(matrizHorarios[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        private int ObtenerIndice(string[] arreglo, string valor)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (arreglo[i].Equals(valor, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ClinicaAgenda agenda = new ClinicaAgenda(50);
            int opcion;

            do
            {
                Console.WriteLine("\n===== AGENDA DE TURNOS DE PACIENTES =====");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Registrar turno");
                Console.WriteLine("3. Listar pacientes");
                Console.WriteLine("4. Listar turnos");
                Console.WriteLine("5. Buscar turnos por cedula");
                Console.WriteLine("6. Mostrar matriz de horarios");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingrese un numero valido.");
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        RegistrarPacienteDesdeConsola(agenda);
                        break;
                    case 2:
                        RegistrarTurnoDesdeConsola(agenda);
                        break;
                    case 3:
                        agenda.ListarPacientes();
                        break;
                    case 4:
                        agenda.ListarTurnos();
                        break;
                    case 5:
                        Console.Write("Ingrese cedula a buscar: ");
                        string cedulaBuscar = Console.ReadLine();
                        agenda.BuscarTurnosPorCedula(cedulaBuscar);
                        break;
                    case 6:
                        agenda.MostrarMatrizHorarios();
                        break;
                    case 0:
                        Console.WriteLine("Gracias por utilizar el sistema.");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            } while (opcion != 0);
        }

        static void RegistrarPacienteDesdeConsola(ClinicaAgenda agenda)
        {
            Console.Write("Cedula: ");
            string cedula = Console.ReadLine();
            Console.Write("Nombres completos: ");
            string nombres = Console.ReadLine();
            Console.Write("Edad: ");
            int edad = int.Parse(Console.ReadLine());
            Console.Write("Telefono: ");
            string telefono = Console.ReadLine();
            Console.Write("Correo: ");
            string correo = Console.ReadLine();
            Console.Write("Direccion: ");
            string direccion = Console.ReadLine();
            Console.Write("Motivo de consulta: ");
            string motivo = Console.ReadLine();

            DatosContacto contacto = new DatosContacto(telefono, correo, direccion);
            Paciente paciente = new Paciente(cedula, nombres, edad, contacto, motivo);
            agenda.RegistrarPaciente(paciente);
        }

        static void RegistrarTurnoDesdeConsola(ClinicaAgenda agenda)
        {
            Console.Write("Cedula del paciente: ");
            string cedula = Console.ReadLine();
            Console.Write("Dia (Lunes a Viernes): ");
            string dia = Console.ReadLine();
            Console.Write("Hora (08:00, 09:00, 10:00, 11:00, 14:00, 15:00): ");
            string hora = Console.ReadLine();
            Console.Write("Especialidad: ");
            string especialidad = Console.ReadLine();
            Console.Write("Medico: ");
            string medico = Console.ReadLine();

            agenda.RegistrarTurno(cedula, dia, hora, especialidad, medico);
        }
    }
}
