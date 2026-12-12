using Microsoft.AspNetCore.Authorization;
using Doccure.SearchService.Context;
using Doccure.SearchService.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doccure.SearchService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorElasticsController(ElasticsearchClient _client, SearchDbContext _context) : ControllerBase
    {
        [Authorize(Policy = "AdminOnly")]
        [HttpPost("create-index")]
        public async Task<IActionResult> CreateIndex()
        {
            const string indexName = "doctors-v2";
            var existsResponse = await _client.Indices.ExistsAsync(indexName);

            if (existsResponse.Exists)
            {
                return BadRequest($"{indexName} index zaten mevcut.");
            }

            var response = await _client.Indices.CreateAsync(
                indexName,
                c => c
                    .Mappings(m => m
                        .Properties(p => p

                            .IntegerNumber("doctorId")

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

                            .Keyword("imageUrl")
                        )
                    )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Elasticsearch index oluşturulamadı."
                );
            }

            return Ok(new
            {
                Message = "Elasticsearch index başarıyla oluşturuldu.",
                IndexName = indexName
            });
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("delete-index")]
        public async Task<IActionResult> DeleteIndex()
        {
            const string indexName = "doctors-v2";

            var existsResponse = await _client.Indices.ExistsAsync(indexName);

            if (!existsResponse.Exists)
            {
                return NotFound($"{indexName} index bulunamadı.");
            }

            var response = await _client.Indices.DeleteAsync(indexName);

            if (!response.IsValidResponse)
            {
                return BadRequest("Elasticsearch index silinemedi.");
            }

            return Ok($"{indexName} index başarıyla silindi.");
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost("sync")]
        public async Task<IActionResult> SyncDoctors()
        {
            const string indexName = "doctors-v2";

            var indexExists = await _client.Indices.ExistsAsync(indexName);

            if (!indexExists.Exists)
            {
                return BadRequest("Önce Elasticsearch index oluşturulmalıdır.");
            }

            var doctors = await _context.Doctors.AsNoTracking().OrderBy(x => x.Id).ToListAsync();

            if (doctors.Count == 0)
            {
                return BadRequest("PostgreSQL üzerinde doktor kaydı bulunamadı.");
            }

            var indexedCount = 0;

            foreach (var doctor in doctors)
            {
                var document = new DoctorSearchDocument
                {
                    DoctorId = doctor.Id,
                    FullName = doctor.FullName,
                    Speciality = doctor.Speciality,
                    BranchName = doctor.BranchName,
                    City = doctor.City,
                    Rating = doctor.Rating,
                    ExperienceYear = doctor.ExperienceYear,
                    IsAvailable = doctor.IsAvailable,
                    ImageUrl = doctor.ImageUrl
                };

                var response = await _client.IndexAsync(
                    document,
                    i => i
                        .Index(indexName)
                        .Id(document.DoctorId)
                );

                if (!response.IsValidResponse)
                {
                    return BadRequest(new
                    {
                        Message = "Indexleme sırasında hata oluştu.",
                        DoctorId = doctor.Id,
                        IndexedCount = indexedCount
                    });
                }

                indexedCount++;
            }

            return Ok(new
            {
                Message = "Doktorlar Elasticsearch'e aktarıldı.",
                PostgreSqlCount = doctors.Count,
                ElasticsearchCount = indexedCount
            });
        }
    }
}
