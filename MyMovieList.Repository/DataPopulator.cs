using MyMovieList.Common.Entities;

namespace MyMovieList.Repository {
    public static class DataPopulator {


        public static void PopulteData() {
            DataToPopulate.tags.ForEach(t => DataContainer<Tag>.Append(t));
            DataToPopulate.movies.ForEach(t => DataContainer<Movie>.Append(t));
            DataToPopulate.movieNames.ForEach(t => DataContainer<MovieName>.Append(t));
            DataToPopulate.movieTags.ForEach(t => DataContainer<MovieTag>.Append(t));
        }
    }
}
