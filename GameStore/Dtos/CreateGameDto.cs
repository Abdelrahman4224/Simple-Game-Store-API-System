using System.ComponentModel.DataAnnotations;

namespace GameStore.Dtos;

public record class CreateGameDto(
    [Required][StringLength(50)]string Name, //DATA ANOTATION , Data anotation is used to validate data inputs 
    int GenreId,
    [Range(1,100)]decimal Price,
    DateOnly ReleaseDate
    );
