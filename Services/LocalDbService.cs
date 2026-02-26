using SQLite;
using EventMaster.Models;

namespace EventMaster.Services
{
    public class LocalDbService
    {
        private const string DbName = "EventMasterLocal.db3";
        private readonly SQLiteAsyncConnection _connection;

        public LocalDbService()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, DbName);
            _connection = new SQLiteAsyncConnection(dbPath);
            InitializeDatabaseAsync().SafeFireAndForget();
        }

        private async Task InitializeDatabaseAsync()
        {
            await _connection.CreateTableAsync<Evento>();
            await _connection.CreateTableAsync<Invitado>();
            await _connection.CreateTableAsync<Insumo>();
            await _connection.CreateTableAsync<ActividadCronograma>();
        }

        public async Task<List<Evento>> ObtenerEventosActivosAsync()
        {
            return await _connection.Table<Evento>()
                                    .Where(e => e.IsActive)
                                    .ToListAsync();
        }

        public async Task<Evento?> ObtenerEventoPorIdAsync(int id)
        {
            return await _connection.Table<Evento>()
                                    .Where(e => e.Id == id && e.IsActive)
                                    .FirstOrDefaultAsync();
        }

        public async Task GuardarEventoAsync(Evento evento)
        {
            if (evento.Id == 0)
            {
                evento.FechaCreacion = DateTime.Now;
                await _connection.InsertAsync(evento);
            }
            else
            {
                evento.FechaModificacion = DateTime.Now;
                await _connection.UpdateAsync(evento);
            }
        }

        public async Task EliminarEventoLogicoAsync(Evento evento)
        {
            evento.IsActive = false;
            evento.FechaModificacion = DateTime.Now;
            await _connection.UpdateAsync(evento);
        }

        public async Task<List<Invitado>> ObtenerInvitadosPorEventoAsync(int eventoId)
        {
            return await _connection.Table<Invitado>()
                                    .Where(i => i.EventoId == eventoId)
                                    .ToListAsync();
        }

        public async Task GuardarInvitadoAsync(Invitado invitado)
        {
            if (invitado.Id == 0)
            {
                await _connection.InsertAsync(invitado);
            }
            else
            {
                await _connection.UpdateAsync(invitado);
            }
        }

        public async Task EliminarInvitadoAsync(Invitado invitado)
        {
            await _connection.DeleteAsync(invitado);
        }

        public async Task<List<ActividadCronograma>> ObtenerCronogramaPorEventoAsync(int eventoId)
        {
            return await _connection.Table<ActividadCronograma>()
                                    .Where(c => c.EventoId == eventoId)
                                    .OrderBy(c => c.HoraInicio)
                                    .ToListAsync();
        }

        public async Task GuardarActividadAsync(ActividadCronograma actividad)
        {
            if (actividad.Id == 0)
            {
                await _connection.InsertAsync(actividad);
            }
            else
            {
                await _connection.UpdateAsync(actividad);
            }
        }

        public async Task EliminarEventoAsync(Evento evento)
        {
            await _connection.DeleteAsync(evento);
        }

        public async Task EliminarActividadAsync(ActividadCronograma actividad)
        {
            await _connection.DeleteAsync(actividad);
        }
    }

    public static class TaskExtensions
    {
        public static async void SafeFireAndForget(this Task task, bool returnToCallingContext = false)
        {
            try
            {
                await task.ConfigureAwait(returnToCallingContext);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

}