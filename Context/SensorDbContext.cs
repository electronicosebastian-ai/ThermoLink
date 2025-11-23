

using Microsoft.EntityFrameworkCore;
using ThermoLink.Models;


namespace ThermoLinkSensor.context
{
    public class SensorDbContext:DbContext
    {
        public SensorDbContext(DbContextOptions<SensorDbContext> options): base(options)
        {
            
        }

        public DbSet<Sensor> Sensors {get; set;}
    }
}