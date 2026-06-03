using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNet.SignalR;

namespace ITNS.ERP.Web.Hubs
{
    public class ERPHub : Hub
    {
        //-----Send a messages to clients----/
        public void Enviar(string nombre, string mensaje)
        {
            //Llamar al metodo addNuevoMensajeEnPagina para actualizar los clientes.
            Clients.All.addNuevoMensajeEnPagina(nombre, mensaje);
            // en este caso el nombre se utilizara para el codigo de la bascula o cualquier dispositivo
        }
        

        //-----(opcional): CONTAR LOS CLIENTES CONECTADOS-----/
        public static int contador = 0;

        public override Task OnConnected()
        {
            contador++;
            //Llamar al metodo mostrarConectados para actualizar los clientes.
            Clients.All.mostrarConectados(contador);
            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            contador--;
            //Llamar al metodo mostrarConectados para actualizar los clientes.
            Clients.All.mostrarConectados(contador);
            return base.OnDisconnected(stopCalled);
        }
        
    }
}