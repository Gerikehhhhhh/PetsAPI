using Microsoft.AspNetCore.Mvc;
using PetsAPI.Models;
using PetsAPI.DTOs;

namespace PetsAPI.Controllers;

public class FajtaController : Controller
{
    [HttpGet("Fajta/GetAll")]
    public IActionResult GetAll()
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                return Ok(context.Fajta.ToList());
            }
        }
        catch (Exception e)
        {
            return BadRequest("Error: " + e.Message);
        }
    }

    [HttpGet("Kutya/GetById/{id}")]
    public IActionResult GetById(int id)
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                if (context.Kutyas.Find(id) == null)
                {
                    return NotFound("Nincs ilyen azonosítójú kutya.");
                }
                
                return Ok(context.Kutyas.Find(id));
            }
        }
        catch (Exception e)
        {
            return NotFound(new Kutya
            {
                Id = -1,
                Nev = e.Message
            });
        }
    }

    [HttpDelete("Kutya/DelById/{id}")]
    public IActionResult DeleteById(int id)
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                if (context.Kutyas.Find(id) == null)
                {
                    return NotFound("Nincs ilyen kutya.");
                }

                return Ok("Sikeres törlés.");
            }
        }
        catch (Exception e)
        {
            return BadRequest("Error: " + e.Message);
        }
    }

    [HttpGet("Kutya/GetAllDTO")]
    public IActionResult GetAllDTO()
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                
            }
        }
        catch (Exception e)
        {
            return NotFound("Error: " + e.Message);
        }
    }

    [HttpPost("Kutya/Add")]
    public IActionResult AddKutya()
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                
            }
        }
        catch (Exception e)
        {
            return NotFound("Error: " + e.Message);
        }
    }

    [HttpPut("Gazda/Update")]
    public IActionResult UpdateGazda()
    {
        try
        {
            using (PetsContext context = new PetsContext())
            {
                if (context.Gazda.Find(int.Parse(Request.Query["id"])) == null)
                {
                    return NotFound("Nincs ilyen azonosítójú gazda.");
                }
                
                return Ok(new Gazdum());
            }
        }
        catch (Exception e)
        {
            return BadRequest("Error: " + e.Message);
        }
    }
}