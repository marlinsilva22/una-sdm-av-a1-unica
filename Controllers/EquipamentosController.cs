using Microsoft.AspNetCore.Mvc;
using ValeAtivos324149349.Data;
using ValeAtivos324149349.Models;

namespace ValeAtivos324149349.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipamentosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EquipamentosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Equipamentos.ToList());
        }

        [HttpPost]
        public IActionResult Post([FromBody] Equipamento equipamento)
        {
            _context.Equipamentos.Add(equipamento);
            _context.SaveChanges();
            return Ok(equipamento);
        }
    }
}