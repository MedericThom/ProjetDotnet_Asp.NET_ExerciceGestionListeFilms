using Microsoft.AspNetCore.Mvc;
using Exercice_GestionListeFilms.Models;

namespace Exercice_GestionListeFilms.Controllers
{
    public class FilmController : Controller
    {

        public static List<Film> listeFilm = new()
        {
            new Film
            {
                Id = 1,
                Titre = "Il faut sauver le soldat Ryan",
                Genre = "Guerre",
                Annee = 1998
            },

            new Film
            {
                Id = 2,
                Titre = "Pearl Harbor",
                Genre = "Guerre",
                Annee = 2001
            },

            new Film
            {
                Id = 3,
                Titre = "Matrix",
                Genre = "Science-Fiction",
                Annee = 1999
            },

            new Film
            {
                Id = 4,
                Titre = "Mad Max: Fury Road",
                Genre = "Action",
                Annee = 2015
            },    
            
            new Film
            {
                Id = 5,
                Titre = "Les infiltrés",
                Genre = "Thriller",
                Annee = 2006
            },      
            
            new Film
            {
                Id = 6,
                Titre = "Shutter Island",
                Genre = "Thriller",
                Annee = 2010
            }
        };

        public IActionResult Index(string? genre = null)
        {
           List<Film> filmFiltreGenre = string.IsNullOrEmpty(genre) ? listeFilm :
                listeFilm.Where(f => f.Genre.Equals(genre,StringComparison.OrdinalIgnoreCase)).ToList();

            //viewData
            ViewData["Title"] = "Liste de films";
            ViewData["NombreFilms"] = filmFiltreGenre.Count;
            
            return View(filmFiltreGenre);
        }

        public IActionResult Details(int id)  //Utilisation de View
        {
            Film filmId = listeFilm.FirstOrDefault(f => f.Id == id);

            if (filmId == null)
            {
                return NotFound();
            }

            ViewBag.NombreFilmsMemeGenre = listeFilm
                .Where(f => f.Genre == filmId.Genre && f.Id != filmId.Id)
                .Count();

            return View(filmId);
        }

        public IActionResult APropos() // Utilisation Tempdata
        {
            TempData["MessageAPropos"] ??= "Bienvenue sur notre catalogue de films !";
            TempData.Keep();
            return View(listeFilm); // ENVOIE LA LISTE VERS @model List <Film>
        }






    }
}
