using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using CrazyMusicians.Models;

using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace CrazyMusicians.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CrazyMusiciansController : ControllerBase
    {
        

        private static List<CrazyMusician> _crazyMusicians = new List<CrazyMusician>
        {

            new CrazyMusician(1, "Ahmet Çalgı", "Ünlü çalgıcı", "Sürekli yanlış nota basar ama çok eğlencelidir."),
            new CrazyMusician(2, "Zeynep Melodi", "Popüler melodi yazarı", "Şarkıları genelde yanlış anlaşılır ama çok sevilir."),
            new CrazyMusician(3, "Cemil Akor", "Akor manyağı", "Sürekli akor değiştirir ama tuhaf şekilde iyidir."),
            new CrazyMusician(4, "Fatma Nota", "Sürpriz nota üreticisi", "Her seferinde sürpriz notalar hazırlar."),
            new CrazyMusician(5, "Hasan Ritim", "Ritim delisi", "Kendi ritim stilini oluşturur, benzersiz ve komiktir."),
            new CrazyMusician(6, "Elif Armoni", "Armoni ustası", "Bazen armonileri yanlış çalar ama yaratıcıdır."),
            new CrazyMusician(7, "Ali Perde", "Perde oyuncusu", "Her perdeyi farklı çalar, şaşırtıcıdır."),
            new CrazyMusician(8, "Ayşe Rezonans", "Rezonans uzmanı", "Rezonans işinde uzmandır ama bazen fazla ses çıkarır."),
            new CrazyMusician(9, "Murat Ton", "Ton ustası", "Tonlamaları bazen komik olur ama hep ilginçtir."),
            new CrazyMusician(10, "Selin Akor", "Akor büyücüsü", "Akor değiştirdiğinde sihir yapmış gibi olur.")

        };

        [HttpGet]
        public IEnumerable<CrazyMusician> GetAll()
        {
            return _crazyMusicians;
        }

        [HttpGet("{id:int:min(1)}")]

        public ActionResult<CrazyMusician> GetMusicianById(int id)
        {
            var musician = _crazyMusicians.FirstOrDefault(x => x.Id == id);
            if(musician is null)
            {
                return NotFound($"Musician Id{id} coudn't found.");
            }

            return Ok(musician);
        }

        [HttpGet("search")]
        public ActionResult<IEnumerable<CrazyMusician>> GetMusicianByName([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Invalid request, enter a valid name");
            
            var searchedMusicians = _crazyMusicians.Where(m => m.FullName.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

            if (searchedMusicians.Count == 0)
                return NotFound();

            return (Ok(searchedMusicians));
        }

        [HttpPost]
        public ActionResult<CrazyMusician> Create([FromBody] CrazyMusician crazyMusician)
        {
            crazyMusician.Id = _crazyMusicians.Max(m => m.Id) + 1;
            _crazyMusicians.Add(crazyMusician);

            return CreatedAtAction(nameof(GetMusicianById), new { id = crazyMusician.Id }, crazyMusician);
        }


        
        
        [HttpPatch("rename/{id:int:min(1)}/{newName}")]
        public IActionResult RenameMusician(int id, string newName, [FromBody] JsonPatchDocument<CrazyMusician> patchDocument)
        {
            var musician = _crazyMusicians.FirstOrDefault(m => m.Id == id);
            if (musician is null)
            {
                return NotFound($"Müzisyen Id {id} bulunamadı");
            }
            musician.FullName = newName;
            patchDocument.ApplyTo(musician);
            return NoContent();
        }
        

        [HttpPut("update/{id:int:min(1)}/{newJob}")]
        public IActionResult UpdateMusicianJob(int id, string newJob)
        {
            var musician = _crazyMusicians.FirstOrDefault(m => m.Id == id);
            if (musician is null)
            {
                return NotFound($"Müzisyen Id {id} bulunamadı");
            }
            musician.Profession = newJob;
            return NoContent();
        }
        
       
        
        [HttpDelete("delete/{musicianName}")]
        public IActionResult DeleteMusician(int? id, string musicianName)
        {
            CrazyMusician musicianRemoved;
            if (id.HasValue)
            {
                musicianRemoved = _crazyMusicians.FirstOrDefault(m => m.Id == id);

            }
            else
            {
                musicianRemoved = _crazyMusicians.FirstOrDefault(m => m.FullName.Equals(musicianName, StringComparison.OrdinalIgnoreCase));
            }
            if (musicianRemoved is null)
            {
                return NotFound("Müzisyen bulunamadı");
            }
            _crazyMusicians.Remove(musicianRemoved);
            return NoContent();
        }

       
    }
}

