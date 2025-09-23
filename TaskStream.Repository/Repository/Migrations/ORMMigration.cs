using Dapper;
using Microsoft.Data.Sqlite;
using TaskStream.Contract.Model.DTO;
using TaskStream.Contract.Repository;
using TaskStream.Infrastructure;
using TaskStream.Repository.Repository.ORMRepository;

public static class ORMMMigration
{
    public async static Task<UserDTO> CheckUrl(string roomName, UserRepository repository)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(roomName))
                throw new ArgumentException("roomName não pode ser vazio");

            var user = repository.GetByUrlAsync(roomName).Result;
            if (user != null) return user;
            var newUser = new UserDTO() { Url = roomName };
            await repository.PostAsync(newUser);
            return newUser;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao criar banco de dados: {ex.Message}");
            return null;
        }
    }
}