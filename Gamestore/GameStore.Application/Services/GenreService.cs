using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class GenreService : IGenreService
{
    private readonly IUnitOfWork unitOfWork;

    public GenreService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task CreateAsync(Genre genre)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByNameAsync(genre.Name);
        if (existingGenre != null)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        await unitOfWork.GenreRepository.AddAsync(genre);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(Guid id)
    {
        Genre? genre = await unitOfWork.GenreRepository.GetByIdAsync(id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {id} not found.");
        }

        var gamesWithGenre = await unitOfWork.GameRepository.GetByGenreIdAsync(id);
        if (gamesWithGenre != null && gamesWithGenre.Any())
        {
            throw new EntityInUseException($"Cannot delete genre with id {id} because it is associated with existing games.");
        }

        var childGenres = await unitOfWork.GenreRepository.GetByParentGenreIdAsync(id);
        if (childGenres != null && childGenres.Any())
        {
            throw new EntityInUseException($"Cannot delete genre with id {id} because it has child genres.");
        }

        unitOfWork.GenreRepository.Delete(genre);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Genre>> GetAllAsync()
    {
        return await unitOfWork.GenreRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Genre>> GetByGameKeyAsync(string gameKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);

        return await unitOfWork.GenreRepository.GetByGameKeyAsync(gameKey);
    }

    public async Task<Genre> GetByIdAsync(Guid id)
    {
        var genre = await unitOfWork.GenreRepository.GetByIdAsync(id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {id} not found.");
        }

        return genre;
    }

    public async Task<IEnumerable<Genre>> GetByParentIdAsync(Guid parentId)
    {
        return await unitOfWork.GenreRepository.GetByParentGenreIdAsync(parentId);
    }

    public async Task UpdateAsync(Genre genre)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByIdAsync(genre.Id);

        if (existingGenre == null)
        {
            throw new EntityNotFoundException($"Genre with id {genre.Id} not found.");
        }

        var existingRecord = await unitOfWork.GenreRepository.GetByNameAsync(genre.Name);
        if (existingRecord != null && existingRecord.Id != genre.Id)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        existingGenre.Name = genre.Name;
        existingGenre.ParentGenreId = genre.ParentGenreId;

        unitOfWork.GenreRepository.Update(existingGenre);
        await unitOfWork.SaveChangesAsync();
    }
}