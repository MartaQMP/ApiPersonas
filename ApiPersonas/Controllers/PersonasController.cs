using ApiPersonas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace ApiPersonas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
    {
        private List<Persona> personas;

        public PersonasController()
        {
            this.personas = new List<Persona>
            {
                new Persona
                {
                    IdPersona = 1,
                    Nombre = "Marta",
                    Email = "marta@email.com",
                    Edad = 21
                },
                new Persona
                {
                    IdPersona = 2,
                    Nombre = "Ana",
                    Email = "ana@email.com",
                    Edad = 53
                },
                new Persona
                {
                    IdPersona = 3,
                    Nombre = "Carlota",
                    Email = "carlota@email.com",
                    Edad = 18
                },
                new Persona
                {
                    IdPersona = 4,
                    Nombre = "Diana",
                    Email = "diana@email.com",
                    Edad = 22
                },
            };
        }

        [HttpGet]
        public ActionResult<List<Persona>> Get()
        {
            return this.personas;
        }

        [HttpGet("{id}")]
        public ActionResult<Persona> Find(int id)
        {
            return this.personas.FirstOrDefault(p => p.IdPersona == id);
        }
    }
}
