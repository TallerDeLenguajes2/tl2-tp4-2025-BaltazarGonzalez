using Microsoft.AspNetCore.Mvc;
using pedidos;
using cadete;
using cliente;
using cadeteria;
using CargarDatos;

namespace MiWebAPI.Controllers
{
    [ApiController]
    [Route("api/{controller}")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria laCadeteria = new Cadeteria("balto",777);
        CargarDatos.AccesoADatosJson cargar = new AccesoADatosJson();
        
        public CadeteriaController()
        {

            
            List<Cadete> cargado =cargar.cargaCadetes();
            laCadeteria.cadetes = cargado;

            List<Pedidos> pedido = cargar.cargarDatos();
            laCadeteria.listadoPedidos = pedido;

            
        }
        [HttpGet("GetPedidos")]
        public ActionResult<List<Pedidos>> GetPedidos()
        {
            string msj = "Estado: 0=pendiente,1=entregado,2=cancelado";
            if (laCadeteria.listadoPedidos != null)
            {
                var respuesta = new{//devuelve listado + estado
                    mensaje = msj,
                    AllPedidos = laCadeteria.listadoPedidos
                };
                return Ok(respuesta);
            }else
            {
                return BadRequest("no hay pedidos hechos");
            }
            
        }
        [HttpGet("GetCadetes")]
        public ActionResult<List<Cadete>> GetCadetes()
        {
            return Ok(laCadeteria.cadetes);
        }
        [HttpPost("AgregarPedido")]
        public ActionResult AgregarPedido([FromBody] Pedidos pedido)
        {
            if (pedido == null)
                return BadRequest("Pedido inválido");

            laCadeteria.AgragarPedido(pedido.nuevo.nombre,pedido.nuevo.direccion,pedido.nuevo.telefono);
            cargar.GuardarPedidos(laCadeteria.listadoPedidos);
            return Created("/api/pedidos/1",pedido);
        }
        [HttpPut("AsignarPedido")] 
        public ActionResult AsignarPedido(int idPedido,int idCadete){
            
            var pedido = laCadeteria.listadoPedidos.FirstOrDefault(p => p.Numero == idPedido);
            if (pedido == null)
            {
                return BadRequest("el pedido no existe");
            }
            
            var cadete = laCadeteria.cadetes.FirstOrDefault(b=> b.Id == idCadete );
            if (cadete == null)
            {
                return BadRequest("el cadete no existe");
            }

            laCadeteria.asignarCadeteApedidos(idCadete,idPedido);
            cargar.GuardarPedidos(laCadeteria.listadoPedidos);
            return Ok(pedido);
            
        }
        [HttpPut("CambiarEstadoPedido")]
        public ActionResult CambiarEstadoPedido(int idPedido,int nuevoEstado){
            var pedido = laCadeteria.listadoPedidos.FirstOrDefault(b=> b.Numero == idPedido);

            if (pedido == null)
            {
                return NotFound("no existe un pedido con ese id");
            }

            pedido.cambiarEstadoPedido(nuevoEstado);
            cargar.GuardarPedidos(laCadeteria.listadoPedidos);
            return Ok("estado cambiado");
        }
        [HttpPut("CambiarCadetePedido")]
        public ActionResult CambiarCadetePedido(int idPedido,int idNuevoCadete){

            var pedido = laCadeteria.listadoPedidos.FirstOrDefault(b=> b.Numero == idPedido);
            if (pedido == null)
            {
                return NotFound("no existe un pedido con ese id");
            }

            var cadete = laCadeteria.cadetes.FirstOrDefault(c=> c.Id == idNuevoCadete);
            if (cadete == null)
            {
                return NotFound("no existe un cadete con ese id");
            }

            laCadeteria.reasingarPedido(idPedido,idNuevoCadete);
            cargar.GuardarPedidos(laCadeteria.listadoPedidos);
            return Ok("pedido reasignado");

        }
       
    }
}