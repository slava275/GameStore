using AutoMapper;
using GameStore.Application.DTOs.Genres;
using GameStore.Application.Interfaces.Services;
using GameStore.Application.Interfaces.UnitOfWork;
using GameStore.Domain.Entities;
using GameStore.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameStore.Application.Services;

public class GenreService : IGenreService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public GenreService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task CreateAsync(GenreCreateRequestDto requestDto)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByNameAsync(requestDto.Genre.Name);
        if (existingGenre != null)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        Genre genre = mapper.Map<Genre>(requestDto.Genre);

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
        if (gamesWithGenre != null)
        {
            throw new EntityInUseException($"Cannot delete genre with id {id} because it is associated with existing games.");
        }

        var childGenres = await unitOfWork.GenreRepository.GetByParentGenreIdAsync(id);
        if (childGenres != null)
        {
            throw new EntityInUseException($"Cannot delete genre with id {id} because it has child genres.");

        }

        unitOfWork.GenreRepository.Delete(genre);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<GenreResponseDto>> GetAllAsync()
    {
        var genres = await unitOfWork.GenreRepository.GetAllAsync();

        return mapper.Map<IEnumerable<GenreResponseDto>>(genres);
    }

    public async Task<IEnumerable<GenreResponseDto>> GetByGameKeyAsync(string gameKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);
        var genres = await unitOfWork.GenreRepository.GetByGameKeyAsync(gameKey);

        return mapper.Map<IEnumerable<GenreResponseDto>>(genres);
    }

    public async Task<GenreResponseDto> GetByIdAsync(Guid id)
    {
        var genre = await unitOfWork.GenreRepository.GetByIdAsync(id);

        if (genre == null)
        {
            throw new EntityNotFoundException($"Genre with id {id} not found.");
        }

        return mapper.Map<GenreResponseDto>(genre);
    }

    public async Task<IEnumerable<GenreResponseDto>> GetByParentIdAsync(Guid parentId)
    {
        var genres = await unitOfWork.GenreRepository.GetByParentGenreIdAsync(parentId);

        return mapper.Map<IEnumerable<GenreResponseDto>>(genres);
    }

    public async Task UpdateAsync(GenreUpdateRequestDto requestDto)
    {
        var existingGenre = await unitOfWork.GenreRepository.GetByIdAsync(requestDto.Genre.Id);

        if (existingGenre == null)
        {
            throw new EntityNotFoundException($"Genre with id {requestDto.Genre.Id} not found.");
        }

        var existingRecord = await unitOfWork.GenreRepository.GetByNameAsync(requestDto.Genre.Name);
        if (existingRecord != null && existingRecord.Id != requestDto.Genre.Id)
        {
            throw new RecordAlreadyExistsException("Genre with the same name already exists.");
        }

        mapper.Map(requestDto.Genre, existingGenre);

        unitOfWork.GenreRepository.Update(existingGenre);
        await unitOfWork.SaveChangesAsync();
    }
}
