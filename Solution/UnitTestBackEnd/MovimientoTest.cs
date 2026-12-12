using AutoMapper;
using DataBackend;
using Moq;
using RepositoryBackEnd.Movimiento;
using ServicesBackEnd;
using ServicesBackEnd.Movimiento;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace UnitTestBackEnd
{
    [TestFixture]
    public class MovimientoTest
    {
        private IMovimientoService _movimientoService;

        [SetUp]
        public void SetUp()
        {
            var mockMovimiento = new Mock<IMovimientoRepository>();

            var mapperConfig = new MapperConfiguration(cfg => { cfg.AddProfile<MappingProfile>(); });
            var mapper = mapperConfig.CreateMapper();

            _movimientoService = new MovimientoService(mockMovimiento.Object, mapper);
        }

        [Test]
        public async Task RealizaTtransaccionAsync()
        {
            var movimientoViewModel = new MovimientoViewModel
            {
                NIdCuenta = null,
                DFechaMovimiento = DateTime.Now,
                NTipoMovimiento = 6,
                NValor = 50,
                LVigente = true
            };

            var ex = Assert.ThrowsAsync<ValidationException>(async () =>
            {
                await _movimientoService.RealizarTransaccionAsync(movimientoViewModel);
            });

            Assert.That(ex.Message, Is.EqualTo("La cuenta es obligatoria"));
        }

        [TestCase(6, 0)]
        [TestCase(6, -500)]
        [TestCase(7, -500)]
        [TestCase(null, 50)]
        [TestCase(8, 50)]
        public void RealizarTransaccion_DatosInvalidos_SeRechaza(int? tipo, int valor)
        {
            var movimiento = NuevoMovimiento(tipo, valor);

            Assert.ThrowsAsync<ValidationException>(() => _movimientoService.RealizarTransaccionAsync(movimiento));
            Assert.That(Validator.TryValidateObject(movimiento, new ValidationContext(movimiento), null, true), Is.False);
        }

        [TestCase(6)]
        [TestCase(7)]
        public void MovimientoViewModel_DatosValidos_PasaLaValidacion(int tipo)
        {
            var movimiento = NuevoMovimiento(tipo, 0.01m);

            Assert.That(Validator.TryValidateObject(movimiento, new ValidationContext(movimiento), null, true), Is.True);
        }

        [Test]
        public void ClienteViewModel_RecibeLaClave_PeroNoLaDevuelveSiNoSeCargo()
        {
            var opciones = new JsonSerializerOptions(JsonSerializerDefaults.Web);

            var entrada = JsonSerializer.Deserialize<ClienteViewModel>("{\"sClave\":\"secreta\"}", opciones);
            var salida = JsonSerializer.Serialize(new ClienteViewModel { NIdCliente = 1 }, opciones);

            Assert.That(entrada!.SClave, Is.EqualTo("secreta"));
            Assert.That(salida, Does.Not.Contain("sClave"));
        }

        private static MovimientoViewModel NuevoMovimiento(int? tipo, decimal valor) => new()
        {
            NIdCuenta = 1,
            DFechaMovimiento = DateTime.Now,
            NTipoMovimiento = tipo,
            NValor = valor,
            LVigente = true
        };
    }
}