namespace Front_Login.Models
{
    public class Especialidad
    {
        // Coincide con: private int idEspecialidad;
        public int IdEspecialidad { get; set; }

        // Coincide con: private String nombreEspecialidad;
        // Se añade '?' para aceptar nulls y corregir CS8618
        public string? NombreEspecialidad { get; set; }

        // Coincide con: private String estadoEspecialidad;
        // Se añade '?' para aceptar nulls y corregir CS8618
        public string? EstadoEspecialidad { get; set; }
    }
}