namespace ReagenBack.Core.Models;

// MODELO

public abstract class NamedOption : IOwnedEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }

    public string Name { get; set; } = default!;
}

public abstract class NamedOptionCreateDto
{
    public string Name { get; set; } = default!;
}

public abstract class NamedOptionReadDto : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

public abstract class NamedOptionMapper<TEntity, TCreateDto, TReadDto>
    : IMapper<TEntity, TCreateDto, TReadDto>
    where TEntity : NamedOption, new()
    where TCreateDto : NamedOptionCreateDto
    where TReadDto : NamedOptionReadDto, new()
{
    public TEntity ToEntity(TCreateDto dto, int id)
    {
        return new() { Id = id, Name = dto.Name };
    }

    public TReadDto ToReadDto(TEntity entity) => new() { Id = entity.Id, Name = entity.Name };
}
