using System.Collections.Generic;
using cliente;
using cadete;

namespace pedidos
{
    public enum estadoEntrega
    {
        pendiente,
        entregado,
        cancelado,
    }
    public class Pedidos
    {
        public int Numero {get;set;}
        public Cliente nuevo {get;set;}  = new Cliente();
        public  estadoEntrega estado  {get;set;}
        public Cadete ?cadete {get;set;} = null;
        
        public Pedidos(){}//deserializar

        public Pedidos( string nombreCliente,string direccion,int telefono)
        {
            Numero = telefono*2;//ASI ES UNICO EL ID
            this.nuevo.nombre = nombreCliente;
            this.nuevo.direccion = direccion;
            this.nuevo.telefono = telefono;
            this.estado = estadoEntrega.pendiente;
        }

        public void asignaCadete(int idCadete,string nombre,string direccion){
            this.cadete = new Cadete(idCadete,nombre,direccion);
             
        }
        public void quitarCadete(){
            this.cadete = null;
        }
        public int idCadete(){
            return cadete.Id;
        }
       
        public string verDireccionCliente(){
            return(" direccion:"+nuevo.direccion);
        }
        public string verDatosCliente(){
            return("Datos Cliente Nombre:"+nuevo.nombre+" telefono:"+nuevo.telefono+"id pedido:"+Numero);
        }
        public void cambiarEstadoPedido(int nuevoEstado){
            if (nuevoEstado == 1)
            {
                estado = estadoEntrega.entregado;
            }
            if (nuevoEstado == 2)
            {
                estado = estadoEntrega.cancelado;
            }
            if(nuevoEstado == 3){
                estado = estadoEntrega.pendiente;
            }
        }
        
    }
}