using System.Data;
using Hotel.AccesoDatos.Contexto;
using Hotel.Dominio.Entidades;
using Hotel.Dominio.InterfazAD;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Hotel.AccesoDatos.Implementaciones
{
    public class UnidadTrabajoEF : IUnidadTrabajoEF
    {
        private readonly HotelContext _contexto;
        private IDbContextTransaction? _transaction;

        public IRepositorioAD<TiposHabitacion> TTipoHabitacion { get; }
        public IRepositorioAD<Habitacione> THabitacion { get; }
        public IRepositorioAD<Cliente> TCliente { get; }
        public IRepositorioAD<Reservacione> TReservacion { get; }
        public IRepositorioAD<Pago> TPago { get; }
        public IRepositorioAD<CategoriasPlatillo> TCategoriaPlatillo { get; }
        public IRepositorioAD<Platillo> TPlatillo { get; }
        public IRepositorioAD<PedidosRestaurante> TPedidoRestaurante { get; }
        public IRepositorioAD<DetallePedido> TDetallePedido { get; }
        public IRepositorioAD<Usuario> TUsuario { get; }

        public UnidadTrabajoEF(HotelContext contexto, ILoggerFactory? loggerFactory = null)
        {
            _contexto = contexto;
            TTipoHabitacion = new RepositorioAD<TiposHabitacion>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<TiposHabitacion>>());
            THabitacion = new RepositorioAD<Habitacione>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Habitacione>>());
            TCliente = new RepositorioAD<Cliente>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Cliente>>());
            TReservacion = new RepositorioAD<Reservacione>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Reservacione>>());
            TPago = new RepositorioAD<Pago>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Pago>>());
            TCategoriaPlatillo = new RepositorioAD<CategoriasPlatillo>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<CategoriasPlatillo>>());
            TPlatillo = new RepositorioAD<Platillo>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Platillo>>());
            TPedidoRestaurante = new RepositorioAD<PedidosRestaurante>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<PedidosRestaurante>>());
            TDetallePedido = new RepositorioAD<DetallePedido>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<DetallePedido>>());
            TUsuario = new RepositorioAD<Usuario>(_contexto, loggerFactory?.CreateLogger<RepositorioAD<Usuario>>());
        }

        public int Completar() => _contexto.SaveChanges();

        public Task<int> CompletarAsync() => _contexto.SaveChangesAsync();

        public void EmpezarTransaccion(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            _transaction = _contexto.Database.BeginTransaction(isolationLevel);
        }

        public async Task EmpezarTransaccionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
        {
            _transaction = await _contexto.Database.BeginTransactionAsync(isolationLevel);
        }

        public void CompletarTran()
        {
            try
            {
                _transaction?.Commit();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task CompletarTranAsync()
        {
            try
            {
                if (_transaction != null)
                    await _transaction.CommitAsync();
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public void Rollback()
        {
            try
            {
                _transaction?.Rollback();
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public async Task RollbackAsync()
        {
            try
            {
                if (_transaction != null)
                    await _transaction.RollbackAsync();
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public void DiscardChanges()
        {
            foreach (var entry in _contexto.ChangeTracker.Entries().ToList())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Reload();
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                }
            }
        }

        public void CerrarConexion()
        {
            _contexto.Database.CloseConnection();
        }

        public Task<bool> PuedeConectarAsync() => _contexto.Database.CanConnectAsync();

        public void Dispose()
        {
            _transaction?.Dispose();
            _contexto.Dispose();
            GC.SuppressFinalize(this);
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction != null)
                await _transaction.DisposeAsync();
            await _contexto.DisposeAsync();
            GC.SuppressFinalize(this);
        }
    }
}
