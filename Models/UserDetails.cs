using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FutureTechAcademy.Models
{
    public class UserDetails
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("studentsId")]
        public string StudentsId { get; set; }

        public string userid { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public string idnumber { get; set; }
        public string date_of_birth { get; set; }
    }
}
