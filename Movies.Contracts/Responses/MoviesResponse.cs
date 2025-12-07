using System;
using System.Collections.Generic;
using System.Text;

namespace Movies.Contracts.Responses
{
    public class MoviesResponse
    {
        public required IEnumerable<MovieResponse> items { get; init; } = Enumerable.Empty<MovieResponse>();
    }
}
