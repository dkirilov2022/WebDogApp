using WebDogApp.Data.Domain;

namespace WebDogApp.Core.Contracts;

public interface IDogService
{
    bool Create(string name, int age, int breedId, string pciture);
    
    bool UpdateDog(int dogId, string name, int age, int breedId, string pciture);
    
    List<Dog> GetDogs();
    
    Dog GetDogById(int dogId);
    
    bool RemoveById(int dogId);
    
    List<Dog> GetDogsByBreedId(string searchStringBreed, string searchStringName, string? searchStringAge);
}