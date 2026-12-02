using WebDogApp.Core.Contracts;
using WebDogApp.Data.Domain;
using WebDogApp.Infrastructure.Data;

namespace WebDogApp.Core.Services;

public class DogService : IDogService
{
    private readonly ApplicationDbContext _context;

    public DogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public bool Create(string name, int age, int breedId, string picture)
    {
        Dog item = new Dog
        {
            Name = name,
            Age = age,
            Breed = _context.Breeds.Find(breedId),
            Picture = picture,
        };

        _context.Dogs.Add(item);
        return _context.SaveChanges() != 0;
    }

    public Dog GetDogById(int dogId)
    {
        return _context.Dogs.Find(dogId);
    }

    public List<Dog> GetDogs()
    {
        List<Dog> dogs = _context.Dogs.ToList();
        return dogs;
    }

    public List<Dog> GetDogsByBreedId(string searchStringBreed, string searchStringName)
    {
        List<Dog> dogs = _context.Dogs.ToList();
        if (!string.IsNullOrEmpty(searchStringBreed) && !string.IsNullOrEmpty(searchStringName))
        {
            dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed) && d.Name.Contains(searchStringName)).ToList();
        }
        else if (!string.IsNullOrEmpty(searchStringName))
        {
            dogs = dogs.Where(d => d.Breed.Name.Contains(searchStringBreed)).ToList();
        }
        else if (!string.IsNullOrEmpty(searchStringName))
        {
            dogs = dogs.Where(d => d.Name.Contains(searchStringName)).ToList();
        }
        
        return dogs;
    }

    public bool RemoveById(int dogId)
    {
        var dog = GetDogById(dogId);
        if (dog == default(Dog))
        {
            return false;
        }
        _context.Dogs.Remove(dog);
        return _context.SaveChanges() != 0;
    }

    public bool UpdateDog(int dogId, string name, int age, int breedId, string picture)
    {
        var dog = GetDogById(dogId);
        if (dog == default(Dog))
        {
            return false;
        }

        dog.Name = name;
        dog.Age = age;
        dog.Breed = _context.Breeds.Find(breedId);
        dog.Picture = picture;
        return _context.SaveChanges() != 0;
    }
}