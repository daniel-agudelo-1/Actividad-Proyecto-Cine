// CineMas/CineMas/Data/DbInitializer.cs
using CineMas.Models;

namespace CineMas.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (context.Movies.Any()) return;

            var movies = new Movie[]
{
    new Movie { Title = "Sueños de Libertad", Synopsis = "Un hombre inocente lucha por su libertad.", Director = "Frank Darabont", Genre = "Drama", PosterPath = "/images/posters/sueñosdelibertad.png", ReleaseYear = 1994, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "El Padrino", Synopsis = "Historia de una familia mafiosa en Nueva York.", Director = "Francis Ford Coppola", Genre = "Crimen", PosterPath = "/images/posters/elpadrino.jpg", ReleaseYear = 1972, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "El Caballero de la Noche", Synopsis = "Batman enfrenta al Joker en Gotham.", Director = "Christopher Nolan", Genre = "Acción", PosterPath = "/images/posters/elCaballeroDeLaNoche.jpg", ReleaseYear = 2008, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Tiempos Violentos", Synopsis = "Historias entrelazadas de crimen y redención.", Director = "Quentin Tarantino", Genre = "Crimen", PosterPath = "/images/posters/tiemposviolentos.jpg", ReleaseYear = 1994, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Forrest Gump", Synopsis = "Un hombre sencillo atraviesa décadas de historia.", Director = "Robert Zemeckis", Genre = "Drama", PosterPath = "/images/posters/forrestgump.jpg", ReleaseYear = 1994, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "El Origen", Synopsis = "Un equipo entra en los sueños para robar ideas.", Director = "Christopher Nolan", Genre = "Ciencia Ficción", PosterPath = "/images/posters/elorigen.jpg", ReleaseYear = 2010, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "El Club de la Pelea", Synopsis = "Un hombre busca sentido y crea un alter ego.", Director = "David Fincher", Genre = "Drama", PosterPath = "/images/posters/clubdelapelea.jpg", ReleaseYear = 1999, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Matrix", Synopsis = "Un programador descubre la verdad sobre la realidad.", Director = "Lana Wachowski", Genre = "Ciencia Ficción", PosterPath = "/images/posters/matrix.jpg", ReleaseYear = 1999, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Buenos Muchachos", Synopsis = "La vida dentro del crimen organizado.", Director = "Martin Scorsese", Genre = "Crimen", PosterPath = "/images/posters/buenosmuchachos.jpg", ReleaseYear = 1990, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Pecados Capitales", Synopsis = "Un thriller sobre un asesino en serie y la culpa.", Director = "David Fincher", Genre = "Suspenso", PosterPath = "/images/posters/pecadoscapitales.jpg", ReleaseYear = 1995, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "El Silencio de los Inocentes", Synopsis = "Una joven agente investiga a un asesino con la ayuda de Hannibal.", Director = "Jonathan Demme", Genre = "Suspenso", PosterPath = "/images/posters/elsilenciodelosinocentes.jpg", ReleaseYear = 1991, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Interestelar", Synopsis = "Exploración espacial para salvar a la humanidad.", Director = "Christopher Nolan", Genre = "Ciencia Ficción", PosterPath = "/images/posters/interestelar.jpg", ReleaseYear = 2014, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Milagros Inesperados", Synopsis = "Historias de una prisión y el milagro de la esperanza.", Director = "Frank Darabont", Genre = "Drama", PosterPath = "/images/posters/milagrosinesperados.jpg", ReleaseYear = 1999, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Gladiador", Synopsis = "Un general convertido en gladiador busca venganza.", Director = "Ridley Scott", Genre = "Acción", PosterPath = "/images/posters/gladiador.jpg", ReleaseYear = 2000, CreatedAt = DateTime.UtcNow },

    new Movie { Title = "Titanic", Synopsis = "Historia de amor en el viaje del Titanic.", Director = "James Cameron", Genre = "Romance", PosterPath = "/images/posters/titanic.jpg", ReleaseYear = 1997, CreatedAt = DateTime.UtcNow }
};

            context.Movies.AddRange(movies);
            context.SaveChanges();
        }
    }
}
