using Microsoft.AspNetCore.Mvc;
using PanelAdministrativo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PanelAdministrativo.Controllers
{
    [Route("api/accesos")]
    public class AccesosController : ControllerBase
    {

        private readonly CSAccesos _csAccesos;
        public AccesosController(CSAccesos csAccesos)
        {
            _csAccesos = csAccesos;
        }


        [HttpGet("{idusuario}")]
        public async Task<IActionResult> GetOpciones(int idusuario)
        {
            var opciones = await _csAccesos.ObtenerPermisosUsuarioAsync(idusuario);
            return Ok(opciones);
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _csAccesos.ObtenerRolesAsync();
            return Ok(roles);
        }
    }
}
