using Microsoft.AspNetCore.Authorization;
using Doccure.SearchService.Models;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Aggregations;
using Elastic.Clients.Elasticsearch.Core.Search;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.SearchService.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AdvancedSearchsController(ElasticsearchClient _client) : ControllerBase
    {
        private const string IndexName = "doctors-v2";


        [HttpGet("search")]
        public async Task<IActionResult> Search(string? query, string? city, string? speciality, double? minRating, bool? isAvailable, int? minExperience, string sortBy = "score", string sortOrder = "desc", int page = 1, int pageSize = 10)
        {
            // --------------------------------------------------
            // 1. PAGINATION KONTROLLERİ
            // --------------------------------------------------

            if (page < 1)
            {
                page = 1;
            }

            if (pageSize < 1)
            {
                pageSize = 10;
            }

            if (pageSize > 50)
            {
                pageSize = 50;
            }


            // --------------------------------------------------
            // 2. QUERY LİSTELERİ
            // --------------------------------------------------

            var mustQueries = new List<Query>();
            var filterQueries = new List<Query>();


            // --------------------------------------------------
            // 3. ANA ARAMA
            // Multi Match + Fuzzy + Boost
            // --------------------------------------------------

            if (!string.IsNullOrWhiteSpace(query))
            {
                mustQueries.Add(
                    new MultiMatchQuery
                    {
                        Query = query,

                        Fields = new[]
                        {
                            "fullName^5",
                            "speciality^3",
                            "branchName^2",
                            "city"
                        },

                        Fuzziness = new Fuzziness("AUTO")
                    }
                );
            }


            // --------------------------------------------------
            // 4. CITY FILTER
            // --------------------------------------------------

            if (!string.IsNullOrWhiteSpace(city))
            {
                filterQueries.Add(
                    new TermQuery
                    {
                        Field = "city.keyword",
                        Value = city
                    }
                );
            }


            // --------------------------------------------------
            // 5. SPECIALITY FILTER
            // --------------------------------------------------

            if (!string.IsNullOrWhiteSpace(speciality))
            {
                filterQueries.Add(
                    new TermQuery
                    {
                        Field = "speciality.keyword",
                        Value = speciality
                    }
                );
            }


            // --------------------------------------------------
            // 6. RATING FILTER
            // --------------------------------------------------

            if (minRating.HasValue)
            {
                filterQueries.Add(
                    new NumberRangeQuery
                    {
                        Field = "rating",
                        Gte = minRating.Value
                    }
                );
            }


            // --------------------------------------------------
            // 7. AVAILABILITY FILTER
            // --------------------------------------------------

            if (isAvailable.HasValue)
            {
                filterQueries.Add(
                    new TermQuery
                    {
                        Field = "isAvailable",
                        Value = isAvailable.Value
                    }
                );
            }


            // --------------------------------------------------
            // 8. EXPERIENCE FILTER
            // --------------------------------------------------

            if (minExperience.HasValue)
            {
                filterQueries.Add(
                    new NumberRangeQuery
                    {
                        Field = "experienceYear",
                        Gte = minExperience.Value
                    }
                );
            }


            // --------------------------------------------------
            // 9. HIGHLIGHT ALANLARI
            // --------------------------------------------------

            var highlightFields =
                new Dictionary<Field, HighlightField>
                {
                    ["fullName"] = new HighlightField(),
                    ["speciality"] = new HighlightField(),
                    ["branchName"] = new HighlightField(),
                    ["city"] = new HighlightField()
                };


            // --------------------------------------------------
            // 10. SORT ORDER
            // --------------------------------------------------

            var order =
                sortOrder.ToLower() == "asc"
                    ? SortOrder.Asc
                    : SortOrder.Desc;


            // --------------------------------------------------
            // 11. ELASTICSEARCH SEARCH
            // --------------------------------------------------

            var response =
                await _client.SearchAsync<DoctorSearchDocument>(
                    s => s

                        .Index(IndexName)

                        .From((page - 1) * pageSize)

                        .Size(pageSize)

                        // ------------------------------------------
                        // QUERY
                        // ------------------------------------------

                        .Query(q =>
                        {
                            q.Bool(b =>
                            {
                                if (mustQueries.Count > 0)
                                {
                                    b.Must(
                                        mustQueries.ToArray()
                                    );
                                }

                                if (filterQueries.Count > 0)
                                {
                                    b.Filter(
                                        filterQueries.ToArray()
                                    );
                                }
                            });
                        })


                        // ------------------------------------------
                        // HIGHLIGHT
                        // ------------------------------------------

                        .Highlight(
                            new Highlight
                            {
                                Fields = highlightFields
                            }
                        )


                        // ------------------------------------------
                        // SORTING
                        // ------------------------------------------

                        .Sort(sort =>
                        {
                            switch (sortBy.ToLower())
                            {
                                case "rating":

                                    sort.Field(
                                        "rating",
                                        order
                                    );

                                    break;


                                case "experience":

                                    sort.Field(
                                        "experienceYear",
                                        order
                                    );

                                    break;


                                case "name":

                                    sort.Field(
                                        "fullName.keyword",
                                        order
                                    );

                                    break;


                                default:

                                    if (string.IsNullOrWhiteSpace(query))
                                    {
                                        sort.Field(
                                            "doctorId",
                                            SortOrder.Asc
                                        );
                                    }

                                    break;
                            }
                        })
                );


            // --------------------------------------------------
            // 12. ELASTICSEARCH HATA KONTROLÜ
            // --------------------------------------------------

            if (!response.IsValidResponse)
            {
                return BadRequest(
                    new
                    {
                        Message =
                            "Elasticsearch araması sırasında hata oluştu."
                    }
                );
            }


            // --------------------------------------------------
            // 13. RESPONSE DATA
            // --------------------------------------------------

            var doctors =
                response.Hits
                    .Select(hit => new
                    {
                        Score = hit.Score,

                        Doctor = hit.Source,

                        Highlight = hit.Highlight
                    })
                    .ToList();


            // --------------------------------------------------
            // 14. TOTAL PAGE
            // --------------------------------------------------

            var totalPages =
                (int)Math.Ceiling(
                    response.Total /
                    (double)pageSize
                );


            // --------------------------------------------------
            // 15. RESPONSE
            // --------------------------------------------------

            return Ok(
                new
                {
                    Query = query,

                    Filters = new
                    {
                        City = city,
                        Speciality = speciality,
                        MinRating = minRating,
                        IsAvailable = isAvailable,
                        MinExperience = minExperience
                    },

                    Sort = new
                    {
                        SortBy = sortBy,
                        SortOrder = sortOrder
                    },

                    Pagination = new
                    {
                        Page = page,
                        PageSize = pageSize,
                        Total = response.Total,
                        TotalPages = totalPages
                    },

                    Data = doctors
                }
            );
        }


        [HttpGet("autocomplete")]
        public async Task<IActionResult> Autocomplete(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Ok(new List<object>());
            }

            var response = await _client.SearchAsync<DoctorSearchDocument>(
                s => s
                    .Index(IndexName)
                    .Size(10)
                    .Query(q => q
                        .Bool(b => b
                            .Should(
                                sh => sh.Prefix(p => p
                                    .Field("fullName.keyword")
                                    .Value(term)
                                ),

                                sh => sh.Prefix(p => p
                                    .Field("speciality.keyword")
                                    .Value(term)
                                ),

                                sh => sh.Prefix(p => p
                                    .Field("branchName.keyword")
                                    .Value(term)
                                ),

                                sh => sh.Prefix(p => p
                                    .Field("city.keyword")
                                    .Value(term)
                                )
                            )
                            .MinimumShouldMatch(1)
                        )
                    )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest(
                    "Autocomplete işlemi sırasında hata oluştu."
                );
            }

            var result = response.Hits
                .Where(x => x.Source != null)
                .Select(x => new
                {
                    x.Source!.DoctorId,
                    x.Source.FullName,
                    x.Source.Speciality,
                    x.Source.BranchName,
                    x.Source.City,
                    x.Source.ImageUrl
                })
                .ToList();

            return Ok(result);
        }

        [HttpGet("aggregations")]
        public async Task<IActionResult> GetAggregations()
        {
            var response = await _client.SearchAsync<DoctorSearchDocument>(
                s => s
                    .Index(IndexName)
                    .Size(0)
                    .Aggregations(a => a

                        .Add("cities", agg => agg
                            .Terms(t => t
                                .Field("city.keyword")
                                .Size(20)
                            )
                        )

                        .Add("specialities", agg => agg
                            .Terms(t => t
                                .Field("speciality.keyword")
                                .Size(30)
                            )
                        )

                        .Add("branches", agg => agg
                            .Terms(t => t
                                .Field("branchName.keyword")
                                .Size(30)
                            )
                        )

                        .Add("average_rating",
                                new Aggregation
                                {
                                    Avg = new AverageAggregation
                                    {
                                        Field = "rating"
                                    }
                                }
                            )
                                                )
            );

            if (!response.IsValidResponse)
            {
                return BadRequest(
                    "Aggregation işlemi sırasında hata oluştu."
                );
            }

            var cities = response.Aggregations
                .GetStringTerms("cities")?
                .Buckets
                .Select(x => new
                {
                    Name = x.Key.ToString(),
                    Count = x.DocCount
                })
                .ToList();

            var specialities = response.Aggregations
                .GetStringTerms("specialities")?
                .Buckets
                .Select(x => new
                {
                    Name = x.Key.ToString(),
                    Count = x.DocCount
                })
                .ToList();

            var branches = response.Aggregations
                .GetStringTerms("branches")?
                .Buckets
                .Select(x => new
                {
                    Name = x.Key.ToString(),
                    Count = x.DocCount
                })
                .ToList();

            var averageRating = response.Aggregations
                .GetAverage("average_rating")?
                .Value;

            return Ok(new
            {
                TotalDoctor = response.Total,

                Cities = cities,

                Specialities = specialities,

                Branches = branches,

                AverageRating = averageRating
            });
        }
    }
}
