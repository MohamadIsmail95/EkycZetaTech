using System.ComponentModel.DataAnnotations;
using Zkyc.Domain.Common;

namespace Zkyc.Domain.Kyc.Generic
{
    public class Continent: Entity<Continent>
    {
        [Required]
        public string Name {get;set;}= string.Empty;
        public string Code {get;set;}= string.Empty;
        public ICollection<Country> Countries {get;set;} = new List<Country>();
    }
}