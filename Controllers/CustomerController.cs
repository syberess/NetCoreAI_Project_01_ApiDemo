using Microsoft.AspNetCore.Mvc;
using NetCoreAI_Project_01_ApiDemo.Entities;
using NetCoreAI_Project_01_ApiDemo.Services;

namespace NetCoreAI_Project_01_ApiDemo.Controllers
{
    // API davranışlarını (otomatik 400 vb.) aktif eder
    [ApiController]
    // Route kökü: api/Customer  (controller adı baz alınır)
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        // Servis: MongoDB üzerinde CRUD yapar
        private readonly MongoDbService _mongoService;

        // DI: Servis dışarıdan enjekte edilir
        public CustomerController(MongoDbService mongoService)
        {
            _mongoService = mongoService;
        }

        // GET api/Customer  -> tüm kayıtları döner (200 OK)
        [HttpGet]
        public async Task<List<Customer>> Get() =>
            await _mongoService.GetAsync();

        // GET api/Customer/{id} -> tek kayıt (bulunamazsa 404)
        // {id:length(24)}: ObjectId uzunluğu kontrolü
        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Customer>> Get(string id)
        {
            var customer = await _mongoService.GetAsync(id);
            if (customer is null) return NotFound(); // 404
            return customer;                         // 200 + JSON
        }

        // POST api/Customer -> yeni kayıt ekler (201 Created)
        [HttpPost]
        public async Task<IActionResult> Post(Customer newCustomer)
        {
            await _mongoService.CreateAsync(newCustomer);
            // Location header: yeni kaydın URL’si
            return CreatedAtAction(nameof(Get), new { id = newCustomer.Id }, newCustomer);
        }

        // PUT api/Customer/{id} -> var olan kaydı tamamen günceller
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Customer updatedCustomer)
        {
            var existing = await _mongoService.GetAsync(id);
            if (existing is null) return NotFound(); // 404

            updatedCustomer.Id = id;                 // güvence: id sabit
            await _mongoService.UpdateAsync(id, updatedCustomer);
            return NoContent();                      // 204
        }

        // DELETE api/Customer/{id} -> kaydı siler
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _mongoService.GetAsync(id);
            if (existing is null) return NotFound(); // 404

            await _mongoService.RemoveAsync(id);
            return NoContent();                      // 204
        }
    }
}
