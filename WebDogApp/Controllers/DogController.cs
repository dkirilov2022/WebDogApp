using Microsoft.AspNetCore.Mvc;
using WebDogApp.Core.Contracts;
using WebDogApp.Core.Services;
using WebDogApp.Data.Domain;
using WebDogApp.Models.Breed;
using WebDogApp.Models.Dog;

namespace WebDogApp.Controllers;

public class DogController : Controller
{
    private readonly IDogService _dogService;
    private readonly IBreedService _breedService;

    public DogController(IDogService dogService, IBreedService breedService)
    {
        this._dogService = dogService;
        this._breedService = breedService;
    }

    public IActionResult Index(string searchStringBreed, string searchStringName, string? searchStringAge)
    {
        List<IndexVM> dogs = _dogService.GetDogsByBreedId(searchStringBreed, searchStringName, searchStringAge)
            .Select(item => new IndexVM
            {
                Id = item.Id,
                Name = item.Name,
                Age = item.Age,
                BreedName = item.Breed.Name,
                Picture = item.Picture,
            }).ToList();
        return this.View(dogs);
    }

    //GET: DogController/Details/5
    public IActionResult Details(int id)
    {
        Dog item = _dogService.GetDogById(id);
        if (item == null)
        {
            return NotFound();
        }
        
        DetailsVM dog = new DetailsVM()
        {
            Id = item.Id,
            Name = item.Name,
            Age = item.Age,
            BreedName = item.Breed.Name,
            Picture = item.Picture,
        };
        return View(dog);
    }

    public IActionResult Create()
    {
        var dog = new CreateVM();
        dog.Breeds = _breedService.GetBreeds()
            .Select(c => new BreedPairViewModel()
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
        return View(dog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([FromForm] CreateVM dog)
    {
        if (ModelState.IsValid)
        {
            var createdId = _dogService.Create(dog.Name, dog.Age, dog.BreedId, dog.Picture);
            if (createdId)
            {
                return RedirectToAction(nameof(Index));
            }
        }
        
        return View();
    }

    public IActionResult Edit(int id)
    {
        Dog item = _dogService.GetDogById(id);
        if (item == null)
        {
            return NotFound();
        }

        EditVM dog = new EditVM()
        {
            Id = item.Id,
            Name = item.Name,
            Age = item.Age,
            BreedId = item.BreedId,
            Picture = item.Picture,
        };
        dog.Breeds = _breedService.GetBreeds()
            .Select(c => new BreedPairViewModel()
            {
                Id = c.Id,
                Name = c.Name,
            }).ToList();
        return View(dog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, EditVM bindingModel)
    {
        if (ModelState.IsValid)
        {
            var updated = _dogService.UpdateDog(id, bindingModel.Name, bindingModel.Age, bindingModel.BreedId, bindingModel.Picture);
            if (updated)
            {
                return this.RedirectToAction("Index");
            }
        }
        return View(bindingModel);
    }

    public IActionResult Delete(int id)
    {
        Dog item = _dogService.GetDogById(id);
        if (item == null)
        {
            return NotFound();
        }

        DeleteVM dog = new DeleteVM()
        {
            Id = item.Id,
            Name = item.Name,
            Age = item.Age,
            BreedName = item.Breed.Name,
            Picture = item.Picture,
        };
        return View(dog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id, IFormCollection collection)
    {
        var deleted = _dogService.RemoveById(id);
        if (deleted)
        {
            return this.RedirectToAction("Index", "Dog");
        }
        else
        {
            return View();
        }
    }
}