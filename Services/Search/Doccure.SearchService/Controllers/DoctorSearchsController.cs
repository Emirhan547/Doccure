using Microsoft.AspNetCore.Authorization;
using Doccure.SearchService.Models;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Core.Search;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.SearchService.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorSearchsController(ElasticsearchClient _client) : ControllerBase
    {
        [HttpGet("match")]
        public async Task<IActionResult> MatchSearch(string query)
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors").Query(q => q.Match(m => m.Field(f => f.FullName).Query(query)
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Arama sırasında hata oluştu.");
            }

            var results = response.Documents.ToList();

            return Ok(results);
        }

        [HttpGet("multi-match")]
        public async Task<IActionResult> MultiMatchSearch(string query)
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors").Query(q => q.MultiMatch(mm => mm.Fields(new[]
                        {
                    "fullName",
                    "speciality",
                    "branchName",
                    "city"
                        })
                        .Query(query)
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Arama sırasında hata oluştu.");
            }

            return Ok(response.Documents);
        }

        [HttpGet("fuzzy")]
        public async Task<IActionResult> FuzzySearch(string query)
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Query(q => q
                    .MultiMatch(mm => mm
                        .Fields(new[]
                        {
                    "fullName",
                    "speciality",
                    "branchName",
                    "city"
                        })
                        .Query(query)
                        .Fuzziness(new Fuzziness("AUTO"))
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Arama sırasında hata oluştu.");
            }

            return Ok(response.Documents);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterSearch(string? query, string? city, string? speciality, double? minRating, bool? isAvailable)
        {
            var mustQueries = new List<Query>();
            var filterQueries = new List<Query>();

            if (!string.IsNullOrWhiteSpace(query))
            {
                mustQueries.Add(new MultiMatchQuery
                {
                    Fields = new[]
                    {
                "fullName",
                "speciality",
                "branchName",
                "city"
            },
                    Query = query
                });
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                filterQueries.Add(new TermQuery
                {
                    Field = "city.keyword",
                    Value = city
                });
            }

            if (!string.IsNullOrWhiteSpace(speciality))
            {
                filterQueries.Add(new TermQuery
                {
                    Field = "speciality.keyword",
                    Value = speciality
                });
            }

            if (minRating.HasValue)
            {
                filterQueries.Add(new NumberRangeQuery
                {
                    Field = "rating",
                    Gte = minRating.Value
                });
            }

            if (isAvailable.HasValue)
            {
                filterQueries.Add(new TermQuery
                {
                    Field = "isAvailable",
                    Value = isAvailable.Value
                });
            }

            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Query(q => q
                    .Bool(b =>
                    {
                        if (mustQueries.Count > 0)
                        {
                            b.Must(mustQueries.ToArray());
                        }

                        if (filterQueries.Count > 0)
                        {
                            b.Filter(filterQueries.ToArray());
                        }
                    })
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Filtreleme sırasında hata oluştu.");
            }

            return Ok(response.Documents);
        }

        [HttpGet("sort")]
        public async Task<IActionResult> SortDoctors(string sortBy = "rating", string sortOrder = "desc")
        {
            var order = sortOrder.ToLower() == "asc"
                ? SortOrder.Asc
                : SortOrder.Desc;

            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Sort(sort =>
                {
                    if (sortBy == "rating")
                    {
                        sort.Field("rating", order);
                    }
                    else if (sortBy == "experience")
                    {
                        sort.Field("experienceYear", order);
                    }
                    else if (sortBy == "name")
                    {
                        sort.Field("fullName.keyword", order);
                    }
                })
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Sıralama sırasında hata oluştu.");
            }

            return Ok(response.Documents);
        }

        [HttpGet("pagination")]
        public async Task<IActionResult> Pagination(int page = 1, int pageSize = 2)
        {
            if (page < 1)
            {
                page = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 2;
            }

            var from = (page - 1) * pageSize;

            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .From(from)
                .Size(pageSize)
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Sayfalama sırasında hata oluştu.");
            }

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = response.Total,
                Data = response.Documents
            });
        }

        [HttpGet("highlight")]
        public async Task<IActionResult> HighlightSearch(string query)
        {
            var highlightFields = new Dictionary<Field, HighlightField>
    {
        {
            new Field("fullName"),
            new HighlightField()
        },
        {
            new Field("speciality"),
            new HighlightField()
        },
        {
            new Field("branchName"),
            new HighlightField()
        },
        {
            new Field("city"),
            new HighlightField()
        }
    };

            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Query(q => q
                    .MultiMatch(mm => mm
                        .Fields(new[]
                        {
                    "fullName",
                    "speciality",
                    "branchName",
                    "city"
                        })
                        .Query(query)
                    )
                )
                .Highlight(new Highlight
                {
                    Fields = highlightFields
                })
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Highlight araması sırasında hata oluştu.");
            }

            var results = response.Hits.Select(hit => new
            {
                Doctor = hit.Source,
                Highlight = hit.Highlight
            });

            return Ok(results);
        }

        [HttpGet("aggregations")]
        public async Task<IActionResult> GetAggregations()
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Size(0)
                .Aggregations(a => a
                    .Add("cities", agg => agg
                        .Terms(t => t
                            .Field("city.keyword")
                        )
                    )
                    .Add("specialities", agg => agg
                        .Terms(t => t
                            .Field("speciality.keyword")
                        )
                    )
                    .Add("availability", agg => agg
                        .Terms(t => t
                            .Field("isAvailable")
                        )
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Aggregation sırasında hata oluştu.");
            }

            var cities = response.Aggregations
                .GetStringTerms("cities")
                ?.Buckets
                .Select(x => new
                {
                    Key = x.Key.ToString(),
                    Count = x.DocCount
                })
                .ToList();

            var specialities = response.Aggregations
                .GetStringTerms("specialities")
                ?.Buckets
                .Select(x => new
                {
                    Key = x.Key.ToString(),
                    Count = x.DocCount
                })
                .ToList();

            return Ok(new
            {
                Cities = cities,
                Specialities = specialities
            });
        }

        [HttpGet("autocomplete")]
        public async Task<IActionResult> AutoComplete(string query)
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Size(10)
                .Query(q => q
                    .Bool(b => b
                        .Should(
                            sh => sh.Prefix(p => p
                                .Field("fullName.keyword")
                                .Value(query)
                            ),
                            sh => sh.Prefix(p => p
                                .Field("speciality.keyword")
                                .Value(query)
                            ),
                            sh => sh.Prefix(p => p
                                .Field("branchName.keyword")
                                .Value(query)
                            ),
                            sh => sh.Prefix(p => p
                                .Field("city.keyword")
                                .Value(query)
                            )
                        )
                        .MinimumShouldMatch(1)
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Autocomplete sırasında hata oluştu.");
            }

            var results = response.Documents
                .Select(x => new
                {
                    x.DoctorId,
                    x.FullName,
                    x.Speciality,
                    x.BranchName,
                    x.City
                })
                .ToList();

            return Ok(results);
        }

        [HttpGet("boost")]
        public async Task<IActionResult> BoostSearch(string query)
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(s => s
                .Indices("doctors")
                .Query(q => q
                    .MultiMatch(mm => mm
                        .Fields(new[]
                        {
                    "fullName^5",
                    "speciality^3",
                    "branchName^2",
                    "city"
                        })
                        .Query(query)
                    )
                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest("Boost araması sırasında hata oluştu.");
            }

            var results = response.Hits
                .Select(hit => new
                {
                    Score = hit.Score,
                    Doctor = hit.Source
                })
                .ToList();

            return Ok(results);
        }
    }
}
