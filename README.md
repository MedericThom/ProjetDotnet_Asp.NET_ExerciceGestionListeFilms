# Exercice Asp .NET Core MVC - Gestion d'une liste de films

Application ASP.NET Core MVC permettant d'afficher une liste de films,
de filtrer par genre via une URL propre, de consulter les détails d'un film
et de visualiser une page récapitulative avec statistiques.

---

## Technologies utilisées

- ASP.NET Core MVC (.NET 8)
- C#
- Bootstrap 5
- Razor Views

---

## Consignes réalisées

### 1. Projet ASP.NET Core MVC nettoyé
- Suppression de HomeController, vues Home, Privacy, Error
- Squelette minimal conservé : `Program.cs`, `appsettings.json`,
  `launchSettings.json`, `_Layout.cshtml`, `wwwroot`

### 2. Modèle Film
```csharp
public class Film
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public string Genre { get; set; }
    public int Annee { get; set; }
}
```

### 3. Contrôleur FilmController — 3 actions

| Action | Description |
|--------|-------------|
| `Index(string? genre = null)` | Affiche tous les films ou filtrés par genre |
| `Details(int id)` | Affiche les détails d'un film spécifique |
| `APropos()` | Affiche les statistiques et un message persistant |

### 4. Liste statique de 6 films

| Id | Titre | Genre | Année |
|----|-------|-------|-------|
| 1 | Il faut sauver le soldat Ryan | Guerre | 1998 |
| 2 | Pearl Harbor | Guerre | 2001 |
| 3 | Matrix | Science-Fiction | 1999 |
| 4 | Mad Max: Fury Road | Action | 2015 |
| 5 | Les Infiltrés | Thriller | 2006 |
| 6 | Shutter Island | Thriller | 2010 |

### 5. Route custom dans Program.cs
```csharp
app.MapControllerRoute(
    name: "films_genre",
    pattern: "films/{genre?}/{action=Index}/{id?}",
    defaults: new { controller = "Film" }
);
```

| URL | Action |
|-----|--------|
| `/films` | Liste complète |
| `/films/Guerre` | Films filtrés par genre |
| `/films/Guerre/Details/1` | Détails d'un film |
| `/films/APropos` | Page récapitulative |

### 6. Vues créées dans Views/Film/

- `Index.cshtml` — liste des films avec boucle `@foreach`
- `Details.cshtml` — informations d'un film via `@Model`
- `APropos.cshtml` — récapitulatif avec statistiques

### 7. Méthodes de passage de données

| Méthode | Où | Utilisation |
|---------|----|-------------|
| `ViewData` | Index | Titre de l'onglet + nombre de films affichés |
| `ViewBag` | Details | Nombre de films du même genre |
| `TempData` | APropos | Message persistant entre les requêtes |

### 8. Menu de navigation dans _Layout.cshtml

- Lien vers la liste complète
- Liens vers catégories : Guerre, Thriller, Action, Science-Fiction
- Lien vers la page À propos

---

## Page À propos

Statistiques affichées :
- Nombre total de films
- Nombre de genres différents
- Film le plus récent
- Film le plus ancien
- Message persistant via `TempData`

---


## Concepts appliqués

- Pattern MVC (Model - View - Controller)
- Routes personnalisées
- Passage de données (ViewData, ViewBag, TempData)
- LINQ (Where, GroupBy, MaxBy, MinBy, Distinct)
- Tag Helpers Razor (asp-action, asp-controller, asp-route-*)
- Layout partagé (_Layout.cshtml)
- Bootstrap 5
