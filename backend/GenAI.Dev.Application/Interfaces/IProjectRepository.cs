using GenAi_Dev.Domain.Entities;

namespace GenAi_Dev.Application.Interfaces;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id);

    Task<List<Project>> GetAllAsync();

    Task AddAsync(Project project);

    Task DeleteAsync(Project project);

    Task SaveChangesAsync();
}