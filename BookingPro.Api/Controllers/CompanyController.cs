using Microsoft.AspNetCore.Mvc;
using BookingPro.Core.Entities;

namespace BookingPro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        // قائمة مؤقتة بدل قاعدة البيانات
        private static List<Company> _companies = new List<Company>();

        // GET: api/company
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_companies);
        }

        // GET: api/company/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var company = _companies.FirstOrDefault(c => c.Id == id);
            if (company == null)
                return NotFound("Company not found");
            return Ok(company);
        }

        // POST: api/company
        [HttpPost]
        public IActionResult Create(Company company)
        {
            company.Id = _companies.Count + 1;
            _companies.Add(company);
            return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
        }

        // PUT: api/company/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, Company updated)
        {
            var company = _companies.FirstOrDefault(c => c.Id == id);
            if (company == null)
                return NotFound("Company not found");

            company.Name = updated.Name;
            company.Description = updated.Description;
            company.Phone = updated.Phone;
            company.Address = updated.Address;

            return Ok(company);
        }

        // DELETE: api/company/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var company = _companies.FirstOrDefault(c => c.Id == id);
            if (company == null)
                return NotFound("Company not found");

            _companies.Remove(company);
            return NoContent();
        }
    }
}
