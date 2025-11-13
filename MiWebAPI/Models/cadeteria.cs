using System.Collections.Generic;
using pedidos;
using cadete;
namespace cadeteria
{
    public class Cadeteria
    {
        public string nombre { get; set; }
        public int telefono { get; set; }
    //private List<Cadete> listaDeCadetes;
        public List<Cadete> cadetes { get; set; }=new List<Cadete>(); //generico
        public List<Pedidos> listadoPedidos { get; set; }=new List<Pedidos>();
        public string asignarCadeteApedidos(int idCadete,int idPedido){
            
            Pedidos ?pedidoEncontrado = null;
            Cadete ?cadeteEncontrado = null;
            foreach (Pedidos a in listadoPedidos)
            {
                if (a.Numero == idPedido)
                {
                    pedidoEncontrado = a;
                }
            }

            if(pedidoEncontrado != null){
                
                foreach (Cadete b in cadetes)
                {
                    if (b.Id == idCadete)
                    {
                        cadeteEncontrado = b;
                    }
                }
            }else
            {
                return("no se encontro pedido\n");
            }

            if (pedidoEncontrado != null && cadeteEncontrado != null)
            {
                pedidoEncontrado.asignaCadete(cadeteEncontrado.Id,cadeteEncontrado.Nombre,cadeteEncontrado.Direccion);
                return("cadete asignado al pedido\n");
            }else
            {
                return("no se encontro pedido ni cadete\n");
            }
        }

        public void AgragarPedido(string nombreC,string direccion,int telefono){
            Pedidos nuevo = new Pedidos(nombreC,direccion,telefono);
            listadoPedidos.Add(nuevo);
        }

        public float JornalACobrar(int idCadete){
            float cobra = 0;
            foreach (Pedidos pedido in listadoPedidos)
            {
                if (pedido.idCadete() == idCadete)
                {
                    if (pedido.estado == estadoEntrega.entregado)
                    {
                        cobra+= 500;
                    }
                }
            }
            return cobra;
        }

        public List<string> datosCadetes(){
            List<string>datos = new List<string>();
            foreach (Cadete a in cadetes)
            {
                datos.Add(a.VerDatosCadete());
            }
            return datos;
        }
        public Cadeteria(string nombre,int telefono){
           
            this.nombre = nombre;
            this.telefono = telefono;
        }

        public void AgregaCadetes(string nombre,string direccion,int id){
            Cadete nuevo = new Cadete(id,nombre,direccion);
            cadetes.Add(nuevo);
        }
        public string obtenerNombreCadeteria(){
            return nombre;
        }
        public int telefonoCadeteria(){
            return telefono;
        }
          public string reasingarPedido(int idPedido,int idCadete){
            
            Cadete elegido = null;
            Pedidos cambiado = null;
            foreach (Cadete a in cadetes)
            {
                foreach (Pedidos p in listadoPedidos)
                {
                    
                    
                    if (p.Numero == idPedido)
                    {
                        
                        cambiado = p;
                        
                    }
                }
                if (a.Id == idCadete)
                {
                    elegido = a;
                }
            }
            if (elegido !=null && cambiado != null)
            {

                cambiado.quitarCadete();
                asignarCadeteApedidos(idCadete,idPedido);
                
                return("pedido reasignado");
            }else
            {
                return("error pa");
            }
            
        }
        
    }
}