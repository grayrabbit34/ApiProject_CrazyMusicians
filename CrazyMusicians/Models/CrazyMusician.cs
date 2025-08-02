using System;
using System.ComponentModel.DataAnnotations;

namespace CrazyMusicians.Models
{
	public class CrazyMusician 
	{
		public int Id { get; set; }

		[Required(ErrorMessage ="Mandatory field.")]
		public string FullName { get; set; }

        [Required(ErrorMessage = "Mandatory field.")]
        public string Profession { get; set; }

        [Required(ErrorMessage = "Mandatory field.")]
        public string FunPersonality { get; set; }

	
		public CrazyMusician (int id, string name, string profession
			, string funPersonality)
		{
			Id = id;
			FullName = name;
			Profession = profession;
			FunPersonality = funPersonality;
		}
	}
}
