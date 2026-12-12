using Microsoft.AspNetCore.Authorization;
using Doccure.SearchService.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.SearchService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorIndexController(ElasticsearchClient _client) : ControllerBase
    {
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("create")]
        public async Task<IActionResult> CreateIndex()
        {
            var indexName = "doctors";

            var existsResponse = await _client.Indices.ExistsAsync(indexName);

            if (existsResponse.Exists)
            {
                return BadRequest("Doctors index zaten mevcut.");
            }

            var response = await _client.Indices.CreateAsync(indexName, c => c.Mappings(m => m.Properties

            (p => p.IntegerNumber("doctorId")

             .Text("fullName", t => t
                 .Fields(f => f
                     .Keyword("keyword")
                 )
             )

             .Text("speciality", t => t
                 .Fields(f => f
                     .Keyword("keyword")
                 )
             )

             .Text("branchName", t => t
                 .Fields(f => f
                     .Keyword("keyword")
                 )
             )

             .Text("city", t => t
                 .Fields(f => f
                     .Keyword("keyword")
                 )
             )

             .DoubleNumber("rating")

             .IntegerNumber("experienceYear")

             .Boolean("isAvailable")
         )
     )
 );

            if (response.IsValidResponse)
            {
                return Ok("Doctors index başarıyla oluşturuldu.");
            }

            return BadRequest("Index oluşturulamadı.");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost("seed")]
        public async Task<IActionResult> SeedDoctors()
        {
            var doctors = new List<DoctorSearchDocument>
            {
                new DoctorSearchDocument
                {
                    DoctorId = 1,
                    FullName = "Dr. Ahmet Yılmaz",
                    Speciality = "Cardiology",
                    BranchName = "Doccure Ataşehir",
                    City = "Istanbul",
                    Rating = 4.8,
                    ExperienceYear = 12,
                    IsAvailable = true
                },

                new DoctorSearchDocument
                {
                    DoctorId = 2,
                    FullName = "Dr. Ayşe Demir",
                    Speciality = "Neurology",
                    BranchName = "Doccure Kadıköy",
                    City = "Istanbul",
                    Rating = 4.6,
                    ExperienceYear = 9,
                    IsAvailable = true
                },

                new DoctorSearchDocument
                {
                    DoctorId = 3,
                    FullName = "Dr. Mehmet Kaya",
                    Speciality = "Cardiology",
                    BranchName = "Doccure Çankaya",
                    City = "Ankara",
                    Rating = 4.9,
                    ExperienceYear = 15,
                    IsAvailable = false
                },

                new DoctorSearchDocument
                {
                    DoctorId = 4,
                    FullName = "Dr. Selin Aksoy",
                    Speciality = "Pediatrics",
                    BranchName = "Doccure Beşiktaş",
                    City = "Istanbul",
                    Rating = 4.7,
                    ExperienceYear = 8,
                    IsAvailable = true
                },

                new DoctorSearchDocument
                {
                    DoctorId = 5,
                    FullName = "Dr. Emre Şahin",
                    Speciality = "Orthopedics",
                    BranchName = "Doccure Bornova",
                    City = "Izmir",
                    Rating = 4.5,
                    ExperienceYear = 11,
                    IsAvailable = true
                }
            };

            foreach (var doctor in doctors)
            {
                var response = await _client.IndexAsync(
                    doctor,
                    i => i
                        .Index("doctors")
                        .Id(doctor.DoctorId)
                );

                if (!response.IsValidResponse)
                {
                    return BadRequest(
                        $"DoctorId {doctor.DoctorId} indexlenirken hata oluştu."
                    );
                }
            }

            return Ok("Demo doktor verileri başarıyla indexlendi.");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteIndex()
        {
            var response = await _client.Indices.DeleteAsync("doctors");

            if (response.IsValidResponse)
            {
                return Ok("Doctors index başarıyla silindi.");
            }

            return BadRequest("Doctors index silinemedi.");
        }
    }
}
