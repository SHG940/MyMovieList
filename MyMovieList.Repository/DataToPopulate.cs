using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository {
    internal static class DataToPopulate {
        internal static readonly List<Tag> tags = new List<Tag> {
            new Tag {
                Id = new Guid("af7a8d31-0d2d-43d7-9b8e-03edf479fe1f"),
                Name = "Sci-fi"
            },
            new Tag {
                Id = new Guid("04050bfc-81b0-4ede-8c0c-f4773921363a"),
                Name = "Action"
            },
            new Tag {
                Id = new Guid("2391df6c-da22-4902-b872-c1fb2be8bb59"),
                Name = "Animation"
            },
            new Tag {
                Id = new Guid("04ace13b-1df6-416d-9539-a2f7d3c38472"),
                Name = "Comedy"
            },
            new Tag {
                Id = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd"),
                Name = "Crime"
            },
            new Tag {
                Id = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044"),
                Name = "Drama"
            },
            new Tag {
                Id = new Guid("a80d7789-681e-4743-959c-1bc1104cf3d5"),
                Name = "Horror"
            },
            new Tag {
                Id = new Guid("c7cde713-9b84-4926-876e-16f9404fe3b7"),
                Name = "Romance"
            },
            new Tag {
                Id = new Guid("c149e028-4b01-48ae-84fc-195216bbb722"),
                Name = "Thriller"
            }
        };

        internal static readonly List<Movie> movies = new List<Movie> {
            new Movie {
                Id = new Guid("1fc45d3b-c0d5-4ed3-b2c2-1609aa9fadbb"),
                Name = "Pulp Ficition",
                ReleaseDate = new DateTime(1994, 10, 14),
                ImdbRate = 8.9f,
                Sinopsis = "The lives of two mob hitmen, a boxer, a gangster and his wife, and a pair of diner bandits intertwine in four tales of violence and redemption."
            },
            new Movie {
                Id = new Guid("ba3acb01-c792-4f96-834d-6da3be866737"),
                Name = "Fight Club",
                ReleaseDate = new DateTime(1999, 10, 15),
                ImdbRate = 8.8f,
                Sinopsis = "An insomniac office worker and a devil-may-care soap maker form an underground fight club that evolves into much more."
            },
            new Movie {
                Id = new Guid("fd5ff757-c1f6-4733-bee1-2ebf5c0bf5c4"),
                Name = "The Godfather",
                ReleaseDate = new DateTime(1972, 3, 24),
                ImdbRate = 9.2f,
                Sinopsis = "The aging patriarch of an organized crime dynasty in postwar New York City transfers control of his clandestine empire to his reluctant youngest son."
            },
            new Movie {
                Id = new Guid("332115e5-9425-4738-b2e8-674d6c2816a5"),
                Name = "The Silence of the Lambs",
                ReleaseDate = new DateTime(1992, 2, 14),
                ImdbRate = 9.2f,
                Sinopsis = "A young F.B.I. cadet must receive the help of an incarcerated and manipulative cannibal killer to help catch another serial killer, a madman who skins his victims."
            },
            new Movie {
                Id = new Guid("0ff29389-d990-434d-8db5-433c18a7438e"),
                Name = "The Lord of the Rings: The Return of the King",
                ReleaseDate = new DateTime(2003, 12, 17),
                ImdbRate = 8.9f,
                Sinopsis = "Gandalf and Aragorn lead the World of Men against Sauron's army to draw his gaze from Frodo and Sam as they approach Mount Doom with the One Ring."
            },
            new Movie {
                Id = new Guid("15354647-ec7e-40c4-964d-9d36709a124e"),
                Name = "Don't Look Up",
                ReleaseDate = new DateTime(2021, 12, 24),
                ImdbRate = 7.2f,
                Sinopsis = "Two low-level astronomers must go on a giant media tour to warn mankind of an approaching comet that will destroy planet Earth."
            },
            new Movie {
                Id = new Guid("a2f094ea-0786-4f3f-af25-ffbcdc9ede54"),
                Name = "Spider-Man: No Way Home",
                ReleaseDate = new DateTime(2021, 12, 17),
                ImdbRate = 8.7f,
                Sinopsis = "With Spider-Man's identity now revealed, Peter asks Doctor Strange for help. When a spell goes wrong, dangerous foes from other worlds start to appear, forcing Peter to discover what it truly means to be Spider-Man."
            },
            new Movie {
                Id = new Guid("c55cf6e2-f5c5-40dc-9efa-880db4430db1"),
                Name = "Encanto",
                ReleaseDate = new DateTime(2021, 11, 24),
                ImdbRate = 7.3f,
                Sinopsis = "A Colombian teenage girl has to face the frustration of being the only member of her family without magical powers."
            },
            new Movie {
                Id = new Guid("29684560-b7fa-4422-8a76-78160cfa3615"),
                Name = "Dune",
                ReleaseDate = new DateTime(2021, 10, 22),
                ImdbRate = 8.1f,
                Sinopsis = "Feature adaptation of Frank Herbert's science fiction novel about the son of a noble family entrusted with the protection of the most valuable asset and most vital element in the galaxy."
            },
            new Movie {
                Id = new Guid("9376673f-0266-49e8-862e-7720f1d2d57f"),
                Name = "The Dark Knight",
                ReleaseDate = new DateTime(2008, 6, 18),
                ImdbRate = 8.0f,
                Sinopsis = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice."
            },
            new Movie {
                Id = new Guid("87d2dac3-1c75-4b42-97da-cc6ae5f8b79b"),
                Name = "Joker",
                ReleaseDate = new DateTime(2019, 10, 4),
                ImdbRate = 8.4f,
                Sinopsis = "In Gotham City, mentally troubled comedian Arthur Fleck is disregarded and mistreated by society. He then embarks on a downward spiral of revolution and bloody crime. This path brings him face-to-face with his alter-ego: the Joker."
            }
        };

        internal static readonly List<MovieTag> movieTags = new List<MovieTag> {
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("1fc45d3b-c0d5-4ed3-b2c2-1609aa9fadbb"),
                TagId = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("1fc45d3b-c0d5-4ed3-b2c2-1609aa9fadbb"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("ba3acb01-c792-4f96-834d-6da3be866737"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("fd5ff757-c1f6-4733-bee1-2ebf5c0bf5c4"),
                TagId = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("fd5ff757-c1f6-4733-bee1-2ebf5c0bf5c4"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("332115e5-9425-4738-b2e8-674d6c2816a5"),
                TagId = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("332115e5-9425-4738-b2e8-674d6c2816a5"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("332115e5-9425-4738-b2e8-674d6c2816a5"),
                TagId = new Guid("c149e028-4b01-48ae-84fc-195216bbb722")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("0ff29389-d990-434d-8db5-433c18a7438e"),
                TagId = new Guid("04050bfc-81b0-4ede-8c0c-f4773921363a")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("0ff29389-d990-434d-8db5-433c18a7438e"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("15354647-ec7e-40c4-964d-9d36709a124e"),
                TagId = new Guid("04ace13b-1df6-416d-9539-a2f7d3c38472")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("15354647-ec7e-40c4-964d-9d36709a124e"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("15354647-ec7e-40c4-964d-9d36709a124e"),
                TagId = new Guid("af7a8d31-0d2d-43d7-9b8e-03edf479fe1f")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("a2f094ea-0786-4f3f-af25-ffbcdc9ede54"),
                TagId = new Guid("04050bfc-81b0-4ede-8c0c-f4773921363a")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("c55cf6e2-f5c5-40dc-9efa-880db4430db1"),
                TagId = new Guid("2391df6c-da22-4902-b872-c1fb2be8bb59")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("c55cf6e2-f5c5-40dc-9efa-880db4430db1"),
                TagId = new Guid("04ace13b-1df6-416d-9539-a2f7d3c38472")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("29684560-b7fa-4422-8a76-78160cfa3615"),
                TagId = new Guid("04050bfc-81b0-4ede-8c0c-f4773921363a")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("29684560-b7fa-4422-8a76-78160cfa3615"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("9376673f-0266-49e8-862e-7720f1d2d57f"),
                TagId = new Guid("04050bfc-81b0-4ede-8c0c-f4773921363a")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("9376673f-0266-49e8-862e-7720f1d2d57f"),
                TagId = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("9376673f-0266-49e8-862e-7720f1d2d57f"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("87d2dac3-1c75-4b42-97da-cc6ae5f8b79b"),
                TagId = new Guid("30cbf163-8789-42ac-bc08-85b080bcb6fd")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("87d2dac3-1c75-4b42-97da-cc6ae5f8b79b"),
                TagId = new Guid("560ef92d-2e02-4483-a8b5-11b8371c3044")
            },
            new MovieTag {
                Id = Guid.NewGuid(),
                MovieId = new Guid("87d2dac3-1c75-4b42-97da-cc6ae5f8b79b"),
                TagId = new Guid("c149e028-4b01-48ae-84fc-195216bbb722")
            }
        };

        internal static List<MovieName> movieNames = new List<MovieName> {
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("1fc45d3b-c0d5-4ed3-b2c2-1609aa9fadbb"),
                Name = "Tiempos Violentos"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("ba3acb01-c792-4f96-834d-6da3be866737"),
                Name = "El Club de la Pelea"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("fd5ff757-c1f6-4733-bee1-2ebf5c0bf5c4"),
                Name = "El Padrino"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("332115e5-9425-4738-b2e8-674d6c2816a5"),
                Name = "El Silencio de los Corderos"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("0ff29389-d990-434d-8db5-433c18a7438e"),
                Name = "El Señor de los Anillos: El Retorno del Rey"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("15354647-ec7e-40c4-964d-9d36709a124e"),
                Name = "No Miren Arriba"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("a2f094ea-0786-4f3f-af25-ffbcdc9ede54"),
                Name = "El Hombre Araña: Sin Camino a Casa"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("29684560-b7fa-4422-8a76-78160cfa3615"),
                Name = "Duna"
            },
            new MovieName {
                Id = Guid.NewGuid(),
                LanguageCode = "ES",
                MovieId = new Guid("9376673f-0266-49e8-862e-7720f1d2d57f"),
                Name = "El Caballero de la Noche"
            }
        };
    }
}