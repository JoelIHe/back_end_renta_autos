using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GDatos.repositorios;
using Logica.DTOs;
using Logica.Util;

namespace Logica.Servicios
{
    public class VehiculoService
    {
        private readonly VehiculosDatos _vehiculos;

        public VehiculoService(VehiculosDatos vehiculos)
        {
            _vehiculos = vehiculos;
        }

        public async Task<List<VehiculoDto>> ListarDisponiblesAsync()
        {
            var lista = await _vehiculos.ListarDisponiblesAsync();
            return lista.Select(v => new VehiculoDto
            {
                IdVehiculo = v.IdVehiculo,
                Placa = v.Placa,
                Anio = v.Anio,
                PrecioDia = v.PrecioDia,
                Disponible = v.Disponible ?? false,
                Modelo = v.IdModeloNavigation?.Nombre,
                Marca = v.IdModeloNavigation?.IdMarcaNavigation?.Nombre
            }).ToList();
        }

        public async Task<Result<bool>> CambiarDisponibilidadAsync(long idVehiculo, bool disponible)
        {
            var ok = await _vehiculos.CambiarDisponibilidadAsync((int)idVehiculo, disponible);
            return ok ? Result<bool>.Success(true) : Result<bool>.Fail("Vehículo no encontrado");
        }
    }
}
