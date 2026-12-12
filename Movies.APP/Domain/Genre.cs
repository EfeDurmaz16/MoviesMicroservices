using CORE.Domain;
using System.ComponentModel.DataAnnotations;

namespace Movies.APP.Domain
{
    public class Genre : Record
    {
        [Required]
        public string Name { get; set; }

        public List<Movie> Movies { get; set; }
            = new();
    }
}
