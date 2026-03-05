using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJueves.Data;
using MvcCubosCarritoJueves.Models;

namespace MvcCubosCarritoJueves.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        public RepositoryCubos(CubosContext context)
        {
            this.context = context;
        }
        public async Task<List<Cubos>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }
        public async Task<List<Cubos>> GetCubosSessionAsync(List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.IdCubo)
                           select datos;
            return await consulta.ToListAsync();
        }
        public async Task<Cubos> FindCuboAsync(int id)
        {
            return await this.context.Cubos.FindAsync(id);
        }
        public async Task CreateCuboAsync(Cubos cubo)
        {
            this.context.Cubos.Add(cubo);
            await this.context.SaveChangesAsync();
        }
        public async Task UpdateCuboAsync(Cubos cubo)
        {
            this.context.Cubos.Update(cubo);
            await this.context.SaveChangesAsync();
        }
        public async Task<int> GetLastIdCompraAsync()
        {
            var consulta = from datos in this.context.Compra
                           select datos;
            Compra compra = await consulta.OrderByDescending(x => x.IdCompra).FirstOrDefaultAsync();
            return compra.IdCompra;
        }
        public async Task CreateCompraAsync(Compra compra)
        {
            this.context.Compra.Add(compra);
            await this.context.SaveChangesAsync();
        }
    }
}
