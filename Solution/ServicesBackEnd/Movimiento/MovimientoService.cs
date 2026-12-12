using AutoMapper;
using DataBackend;
using RepositoryBackEnd.Cuenta;
using RepositoryBackEnd.Movimiento;
using SharedBackEnd;
using System.ComponentModel.DataAnnotations;

namespace ServicesBackEnd.Movimiento
{
    public class MovimientoService : IMovimientoService
    {
        private readonly IMovimientoRepository _movimientoRepository;
        private readonly IMapper _mapper;

        public MovimientoService(IMovimientoRepository movimientoRepository, IMapper mapper)
        {
            _movimientoRepository = movimientoRepository;
            _mapper = mapper;
        }

        public async Task<string> RealizarTransaccionAsync(MovimientoViewModel Movimiento)
        {
            if (Movimiento.NIdCuenta == null)
            {
                throw new ValidationException("La cuenta es obligatoria");
            }

            if (Movimiento.NValor is not > 0)
            {
                throw new ValidationException("El valor del movimiento debe ser mayor a cero");
            }

            if (Movimiento.NTipoMovimiento != (int)Tipo_Movimiento.RETIRO && Movimiento.NTipoMovimiento != (int)Tipo_Movimiento.DEPOSITO)
            {
                throw new ValidationException("El tipo de movimiento debe ser 6: Retiro o 7: Depósito");
            }

            var movimientoEntity = _mapper.Map<MovimientoViewModel>(Movimiento);

            return await _movimientoRepository.RealizarTransaccionAsync(movimientoEntity);
        }

        public async Task<MovimientoViewModel> GetMovimientoByIdAsync(int id)
        {
            var movimiento = await _movimientoRepository.GetMovimientoByIdAsync(id);

            var movimientoViewModel = _mapper.Map<MovimientoViewModel>(movimiento);

            return movimientoViewModel;
        }

        public async Task<CuentaMovimientoViewModel> GetMovimientoByIdCuentaAsync(int idCuenta)
        {
            var movimiento = await _movimientoRepository.GetMovimientoByIdCuentaAsync(idCuenta);

            var movimientoViewModel = _mapper.Map<CuentaMovimientoViewModel>(movimiento);

            return movimientoViewModel;
        }
    }
}