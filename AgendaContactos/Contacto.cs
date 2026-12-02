namespace AgendaContactos;

// Representa la informacion de una persona en la agenda
public class Contacto
{
    public string Nombre { get; }
    public string Telefono { get; }
    public string CorreoElectronico { get; }

    public Contacto(string nombre, string telefono, string correoElectronico)
    {
        Nombre = nombre;
        Telefono = telefono;
        CorreoElectronico = correoElectronico;
    }

    public override string ToString() =>
        $"Nombre: {Nombre}\nTelefono: {Telefono}\nCorreo: {CorreoElectronico}";
}
