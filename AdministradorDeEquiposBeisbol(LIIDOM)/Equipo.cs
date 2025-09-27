using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdministradorDeEquiposBeisbol_LIIDOM_
{
    public class Equipo { 
    
       public string NombreEquipo { get; set; }
       public List<Jugador> Jugadores { get; set; }

        public Equipo(string TigueresDelLicey)
        {
            NombreEquipo = TigueresDelLicey;
            Jugadores = new List<Jugador>();
        }
        public void agregarJugador(Jugador jugador)
        {
            if (Jugadores.Count < 25)
            {
                Jugadores.Add(jugador);
                Console.WriteLine($"Jugador {jugador.Nombre} agregado al equipo {NombreEquipo}.");
            }
            else
            {
                Console.WriteLine("No se pueden agregar más jugadores. El equipo ya tiene 25 jugadores.");
            }
        }
    }
      
}
