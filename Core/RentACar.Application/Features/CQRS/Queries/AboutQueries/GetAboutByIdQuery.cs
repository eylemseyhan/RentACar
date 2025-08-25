using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentACar.Application.Features.CQRS.Queries.AboutQueries
{
    public class GetAboutByIdQuery
    {
        // Constructor is created to enforce that an ID must be provided 
        // when creating this query, ensuring the query is always valid.
        public GetAboutByIdQuery(int id)
        {
            Id = id;
        }
        // Only the ID field is included because this query's purpose is to fetch a single About record by its unique ID. 
        public int Id { get; set; }
    }
}
