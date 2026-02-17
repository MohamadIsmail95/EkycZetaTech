using System.ComponentModel.DataAnnotations;
using Zkyc.Domain.Common;
using Zkyc.Domain.Kyc.Clients;

namespace Zkyc.Domain.Kyc.Generic
{
    public class Country: Entity<Country>
    {
        [Required]
        [MaxLength(100)]
        public string Name {get;set;}= string.Empty;
        [Required]
        [MaxLength(3)]
        [MinLength(3)]
        public string Code {get;set;}= string.Empty; 
        [MaxLength(5)]
        [MinLength(2)]
        public string PhoneExtension {get;set;}= string.Empty;
        public string Icon {get;set;}= string.Empty;
        public string ContinentId {get;set;} = string.Empty;
        public Continent? Continent {get;set;}   
        public ICollection<Document> Documents {get;set;} = new List<Document>();
        public ICollection<Client> Clients {get;set;} = new List<Client>();
    }
}