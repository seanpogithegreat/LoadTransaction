using Microsoft.AspNetCore.Mvc;
using LoadTransactionAPI.Models;
using LoadTransactionAPI.Services;

namespace LoadTransactionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoadController : ControllerBase
    {
        private readonly AppService service;

        public LoadController(AppService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(service.ViewLoads());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var load = service.GetLoad(id);

            if (load == null)
                return NotFound();

            return Ok(load);
        }

        [HttpPost]
        public IActionResult Create([FromBody] LoadModel model)
        {
            service.AddLoad(
                model.MobileNumber,
                model.Network,
                model.Amount);

            return Ok("Load Added Successfully");
        }

        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] LoadModel model)
        {
            service.UpdateLoad(
                id,
                model.MobileNumber,
                model.Network,
                model.Amount);

            return Ok("Load Updated Successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            service.DeleteLoad(id);

            return Ok("Load Deleted Successfully");
        }
    }
}