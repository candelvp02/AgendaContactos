namespace AgendaContactos;

//Nodo de la lista simplemente enlazada
internal class NodoContacto
{
    public Contacto Contacto { get; }
    public NodoContacto? Siguiente { get; set; }

    public NodoContacto(Contacto contacto)
    {
        Contacto = contacto;
    }
}
