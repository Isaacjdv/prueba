namespace Front_Login.Models
{
    public class Doctor
    {
        // Coincide con: private int idDoctor;
        public int IdDoctor { get; set; }

        // Coincide con: private String nombreDoctor;
        public string? NombreDoctor { get; set; }

        // Coincide con: private String apellidosDoctor;
        public string? ApellidosDoctor { get; set; }

        // Coincide con: private String emailDoctor;
        public string? EmailDoctor { get; set; }

        // Coincide con: private int edadDoctor;
        public int EdadDoctor { get; set; }

        // Coincide con: private String estadoDoctor;
        public string? EstadoDoctor { get; set; }

        // Coincide con: private Especialidad fkIdEspecialidad;
        // Se añade '?' porque el objeto Especialidad puede ser null.
        public Especialidad? FkIdEspecialidad { get; set; }
    }
}