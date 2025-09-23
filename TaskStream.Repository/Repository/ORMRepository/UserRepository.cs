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
    public class UserRepository: IRepository<UserDTO>
    {
        public readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<UserDTO>? GetByUrlAsync(string url)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Url == url);
            if (user != null) return user;
            return null;
        }
        public async Task<UserDTO> GetByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null) return user;
            throw new KeyNotFoundException($"User with ID {id} not found.");
        }
        public async Task<List<UserDTO>> GetAll()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<UserDTO> PostAsync(UserDTO objectToPost)
        {
            await _context.AddAsync(objectToPost);
            await _context.SaveChangesAsync();
            return objectToPost;
        }
        public async Task<UserDTO> PutAsync(UserDTO objectToPut)
        {
            _context.Update(objectToPut);
            await _context.SaveChangesAsync();
            return objectToPut;
        }
        public async Task<UserDTO> DeleteAsync(int id)
        {
            var toDelete = await GetByIdAsync(id);
            _context.Remove(toDelete);
            await _context.SaveChangesAsync();
            return toDelete;
        }
    }
}
