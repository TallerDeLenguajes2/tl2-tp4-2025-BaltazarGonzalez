using System.Linq;
using pedidos;
using cadete;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace CargarDatos
{
    


    public interface IAccesoADatos
    {
        List<Pedidos>cargarDatos();
        void GuardarPedidos(List<Pedidos>allPedidos);
        
    }
   
    
    
    public class AccesoADatosJson:IAccesoADatos{
        
        private string ruta ="data/pedidos.json";
       
        public List<Pedidos>cargarDatos(){
            if (!File.Exists(ruta))
            {
                return new List<Pedidos>();
            }
            var json = File.ReadAllText(ruta);
            return JsonSerializer.Deserialize<List<Pedidos>>(json) ?? new List<Pedidos>();
        }

        public  void GuardarPedidos(List<Pedidos>allPedidos){
           List<Pedidos>existentes = new List<Pedidos>();
           var LeerJson = File.ReadAllText(ruta);
           existentes = JsonSerializer.Deserialize<List<Pedidos>>(LeerJson)?? new();

           foreach (var a in allPedidos)
           {
                var pedido  = existentes.FirstOrDefault(p=>p.Numero == a.Numero);
                if (pedido != null)
                {
                    pedido.estado = a.estado;
                    pedido.cadete = a.cadete;
                }else
                {
                    existentes.Add(a);
                }
           }

           string MiJson = JsonSerializer.Serialize(existentes,new JsonSerializerOptions{WriteIndented = true});
           File.WriteAllText(ruta,MiJson);
           
        }
        private string ruta2 = "data/cadetes.json";
        public List<Cadete>cargaCadetes(){
            if (!File.Exists(ruta2))
            {
                return new List<Cadete>();
            }
            var json = File.ReadAllText(ruta2);
            return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>();
        }


    }
}    