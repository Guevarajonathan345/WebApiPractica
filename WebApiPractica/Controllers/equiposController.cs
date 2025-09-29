using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiPractica.Models;

namespace WebApiPractica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class equiposController : ControllerBase
    {
        private readonly equiposContext _equiposContext;
        public equiposController(equiposContext equiposContext)
        {
            _equiposContext = equiposContext;
        }

    //GET: api/equipos/GetAll
    [HttpGet]
    [Route("GetAll")]
    public IActionResult Get()
    {
        List<equipos> listadoEquipos = (from e in _equiposContext.equipos
                                            select e).ToList();
            if (listadoEquipos.Count == 0)
            {
             return NotFound();
            }

         return Ok(listadoEquipos);
        }
    }
}

