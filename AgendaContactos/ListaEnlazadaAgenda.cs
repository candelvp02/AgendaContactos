namespace AgendaContactos;

//Lista simplemente enlazada para administrar contactos
public class ListaEnlazadaAgenda
{
    private NodoContacto? cabeza;
    private NodoContacto? cola;

    public bool EstaVacia => cabeza is null;

    //Inserta un contacto al final de la lista
    public void Agregar(Contacto contacto)
    {
        var nuevoNodo = new NodoContacto(contacto);

        if (EstaVacia)
        {
            cabeza = nuevoNodo;
            cola = nuevoNodo;
            return;
        }

        cola!.Siguiente = nuevoNodo;
        cola = nuevoNodo;
    }

    //Elimina la primera coincidencia de nombre, sin distinguir mayusculas
    public bool EliminarPorNombre(string nombre)
    {
        NodoContacto? anterior = null;
        var actual = cabeza;

        while (actual is not null)
        {
            if (string.Equals(actual.Contacto.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
            {
                if (anterior is null)
                    cabeza = actual.Siguiente;
                else
                    anterior.Siguiente = actual.Siguiente;

                if (actual == cola)
                    cola = anterior;

                return true;
            }

            anterior = actual;
            actual = actual.Siguiente;
        }

        return false;
    }

    //Devuelve los contactos en el orden en que fueron agregados
    public IEnumerable<Contacto> ObtenerTodos()
    {
        var actual = cabeza;
        while (actual is not null)
        {
            yield return actual.Contacto;
            actual = actual.Siguiente;
        }
    }
}
