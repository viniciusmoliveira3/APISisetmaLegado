using APISisetmaLegado.DTOs.DTOsRequest;
using APISisetmaLegado.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using System.Threading.Tasks;

namespace APISisetmaLegado.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistroController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Cadastrar( [FromServices] IRegistroService registeredServices ,[FromBody] RegistroRequestDto request)
        {
            try
            {
                int idUsuario = Convert.ToInt32(HttpContext.Session.GetInt32("IdUsuario"));

                 var response =  await registeredServices.AdicionarRegistroAsync(request, idUsuario);


                return Ok(response);
                
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    mensagem = "Erro interno",
                    detalhe = ex.Message
                });
            }

        }
        [HttpPut]
        public async Task<IActionResult> Alterar([FromServices] IRegistroService registeredServices, [FromBody] RegistroRequestDto request)
        {
            try
            {
                int idUsuario = Convert.ToInt32(HttpContext.Session.GetInt32("IdUsuario"));

                var response = await registeredServices.AlterarRegistroAsync(request, idUsuario);


                return Ok(response);

            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    mensagem = "Erro interno",
                    detalhe = ex.Message
                });
            }

        }
        [HttpGet]
        public async Task<IActionResult> GetRegistro([FromServices] IRegistroService registeredServices, [FromBody] int idRegistro)
        {
            try
            {
                int idUsuario = Convert.ToInt32(HttpContext.Session.GetInt32("IdUsuario"));

                var response = await registeredServices.GetById(idRegistro);


                return Ok(response);

            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    mensagem = "Erro interno",
                    detalhe = ex.Message
                });
            }

        }
    }
}
