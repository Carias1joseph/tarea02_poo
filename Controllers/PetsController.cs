using Microsoft.AspNetCore.Mvc;
using PumaGram.Api.Entities;

namespace PumaGram.Api.Controllers
{
    [ApiController]
    [Route("api/pets")]
    public class PetsController : ControllerBase
    {
        private readonly List<PetEntity> _pets = [
            new PetEntity{ Id = 1, Color = "Negro", Nombre = "Chele", Raza = "Pitbull", tamaño = 0.6m},
            new PetEntity{ Id = 2,Color = "Blanco", Nombre = "El quemado", Raza = "Chihuahua", tamaño = 0.2m},
            new PetEntity{ Id = 3,Color = "Naranja", Nombre = "El Mandarino", Raza = "Aguacate", tamaño = 0.4m},
            new PetEntity{ Id = 4, Color = "Cafe", Nombre = "El Indio", Raza = "Pastor", tamaño = 1m},
        ];

        public PetsController()
        {

        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_pets);
        }

        //ROUTE: api/pets/1
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_pets.FirstOrDefault(p => p.Id == id));

        }

        [HttpPost]
        public IActionResult Post([FromBody] PetEntity pet)
        {
            _pets.Add(pet);
            Console.WriteLine($"Mascota Agregada: {pet.Id} - {pet.Nombre}");
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] PetEntity updatePet)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);

            if (pet != null)
            {
                _pets.Remove(pet);
                _pets.Add(updatePet);
                Console.WriteLine($"Mascota Editada: {updatePet.Id} - {updatePet.Nombre}");

            }
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var pet = _pets.FirstOrDefault(p => p.Id == id);

            if (pet != null)
            {
                _pets.Remove(pet);
                Console.WriteLine($"Mascota Borrada: {pet.Id} - {pet.Nombre}");
            }
            return Ok();
        }

    }
}