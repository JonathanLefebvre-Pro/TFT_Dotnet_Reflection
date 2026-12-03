using Exercices.Dtos;
using Exercices.Entities;
using Newtonsoft.Json;

namespace Exercices.Test;

public class UnitTest1
{
    [Fact]
    public void Ex08_Equality_ReturnTrue()
    {
        //Arrange
        Movie movie = new Movie { Id = 1, Titre = "Inception", Annee = 2010, Note = 8.8, NullableTest = 20 };
        string obj1 = JsonConvert.SerializeObject(movie);


        //Act
        MovieDto dto = Ex08.Mapper<Movie, MovieDto>(movie);
        string obj2 = JsonConvert.SerializeObject(dto);

        //Assert
        Assert.Equal(obj1, obj2);
    }
}