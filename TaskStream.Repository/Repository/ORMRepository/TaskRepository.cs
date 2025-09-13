using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Repository;
using TaskStream.Infrastructure;

namespace TaskStream.Repository.ORMRepository
{
    public class TaskRepository : IRepository<TaskDTO>
    {
        public readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskDTO> GetByIdAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task != null) return task;
            throw new KeyNotFoundException($"Task with ID {id} not found.");
        }
        public async Task<List<TaskDTO>> GetAll()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskDTO> PostAsync(TaskDTO objectToPost)
        {
            await _context.AddAsync(objectToPost);
            await _context.SaveChangesAsync();
            return objectToPost;
        }
        public async Task<TaskDTO> PutAsync(TaskDTO objectToPut)
        {
            _context.Update(objectToPut);
            await _context.SaveChangesAsync();
            return objectToPut;
        }
        public async Task<TaskDTO> DeleteAsync(int id)
        {
            var toDelete = await GetByIdAsync(id);
            _context.Remove(toDelete);
            await _context.SaveChangesAsync();
            return toDelete;
        }
    }
}


