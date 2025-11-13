using System.Collections.Generic;

namespace cadete
{
    public class Cadete
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Direccion { get; set; }

    // Constructor sin parámetros (requerido para la deserialización)
    public Cadete() { }

    // Constructor con parámetros (útil si querés crear objetos manualmente)
    public Cadete(int id, string nombre, string direccion)
    {
        Id = id;
        Nombre = nombre;
        Direccion = direccion;
    }

    public string VerDatosCadete()
    {
        return $"Nombre cadete: {Nombre} | Id: {Id} | Dirección: {Direccion}";
    }
}

}