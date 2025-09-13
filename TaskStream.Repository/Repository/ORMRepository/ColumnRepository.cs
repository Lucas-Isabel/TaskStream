using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Repository;
using TaskStream.Infrastructure;

namespace TaskStream.Repository.Repository.ORMRepository
{
    public class ColumnRepository : IRepository<ColumnsDataDTO>
    {
        public readonly AppDbContext _context;

        public ColumnRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ColumnsDataDTO> GetByIdAsync(int id)
        {
            var column = await _context.Columns.FindAsync(id);
            if (column != null) return column;
            throw new KeyNotFoundException($"Column with ID {id} not found.");
        }
        public async Task<List<ColumnsDataDTO>> GetAll()
        {
            return await _context.Columns.ToListAsync();
        }

        public async Task<ColumnsDataDTO> PostAsync(ColumnsDataDTO objectToPost)
        {
            await _context.AddAsync(objectToPost);
            await _context.SaveChangesAsync();
            return objectToPost;
        }
        public async Task<ColumnsDataDTO> PutAsync(ColumnsDataDTO objectToPut)
        {
            _context.Update(objectToPut);
            await _context.SaveChangesAsync();
            return objectToPut;
        }
        public async Task<ColumnsDataDTO> DeleteAsync(int id)
        {
            var toDelete = await GetByIdAsync(id);
            _context.Remove(toDelete);
            await _context.SaveChangesAsync();
            return toDelete;
        }
    }
}
