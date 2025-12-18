using AppBoda.Domain.Entities;
using AppBoda.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppBoda.Data
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppBodaDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppBodaDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            var query = _dbSet.AsQueryable();

            // Incluir todas las propiedades de navegación de tipo clase y lista
            var navigationProperties = typeof(T).GetProperties()
                .Where(p => (p.PropertyType.IsClass && p.PropertyType != typeof(string)) ||
                            (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(List<>)))
                .Select(p => p.Name);

            foreach (var property in navigationProperties)
            {
                query = query.Include(property);
                // Incluir propiedades de navegación de segundo nivel específicas (como "Reacciones" en "Comentarios")
                if (property == "Comentarios")
                {
                    var comentariosType = typeof(T).GetProperty(property)?.PropertyType.GetGenericArguments().FirstOrDefault();

                    query = query.Include("Comentarios.Reacciones"); // Incluir el autor de cada comentario
                    if (typeof(T) != typeof(Usuario))
                        query = query.Include("Comentarios.Autor");
                    /*
                    if (comentariosType != null)
                    {
                        var secondLevelNavigationProperties = comentariosType.GetProperties()
                            .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(List<>))
                            .Select(p => p.Name);

                        foreach (var secondLevelProperty in secondLevelNavigationProperties)
                        {
                            if (secondLevelProperty == "Reacciones")
                                query = query.Include($"{property}.{secondLevelProperty}");
                        }
                    }*/
                }
            }

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var query = _dbSet.AsQueryable();

            // Incluir todas las propiedades de navegación de tipo clase y lista
            var navigationProperties = typeof(T).GetProperties()
                .Where(p => (p.PropertyType.IsClass && p.PropertyType != typeof(string)) ||
                            (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(List<>)))
                .Select(p => p.Name);

            foreach (var property in navigationProperties)
            {
                query = query.Include(property);
            }

            return await query.ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
