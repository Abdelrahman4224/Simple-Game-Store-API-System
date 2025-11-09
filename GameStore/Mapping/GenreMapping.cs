using GameStore.Dtos;
using GameStore.Entities;

namespace GameStore.Mapping;


//class to map entity to DTO

public static class GenreMapping
{

    public static GenreDto ToDto(this Genre genre)
    {

        return new GenreDto(genre.Id, genre.Name);


    }



}