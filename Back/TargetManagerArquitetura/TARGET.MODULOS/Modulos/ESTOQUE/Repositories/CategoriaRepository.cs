using TARGET.MODULOS.Data;
using Microsoft.EntityFrameworkCore;
using TARGET.MODULOS.Modulos.COMUM.Repositories;
using TARGET.MODULOS.Modulos.ESTOQUE.Entidades;

namespace TARGET.MODULOS.Modulos.ESTOQUE.Repositories
{
    public class CategoriaRepository <T>: BaseRepository<Categoria> where T : TargetDbContextComum<T>
    {
        public CategoriaRepository(T context) : base(context) { }
        public async Task<bool> NomeJaExiste(string nome, Guid? id = null) => id.HasValue ? await DbSet.AnyAsync(c => c.Nome == nome && c.Id != id.Value) : await DbSet.AnyAsync(c => c.Nome == nome);
        
        public async Task<List<Categoria>> ObterCategoriasESubCategorias()
        {
            return await DbSet.Include(c => c.Subcategorias).Where(c=> c.CategoriaPaiId == null).ToListAsync();
        }
    
    }
}
