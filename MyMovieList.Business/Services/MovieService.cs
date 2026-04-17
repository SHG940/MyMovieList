using MyMovieList.Business.Contracts;
using MyMovieList.Common.Common.Pagination;
using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Business.Services {
    public class MovieService : IMovieService {
        private readonly IMovieRepository movieRepository;
        private readonly IMovieNameRepository movieNameRepository;
        private readonly IMovieTagRepository movieTagRepository;
        private readonly ITagRepository tagRepository;

        public MovieService(IMovieRepository movieRepository, IMovieNameRepository movieNameRepository,
            IMovieTagRepository movieTagRepository, ITagRepository tagRepository) {
            this.movieRepository = movieRepository;
            this.movieNameRepository = movieNameRepository;
            this.movieTagRepository = movieTagRepository;
            this.tagRepository = tagRepository;
        }

        public Movie GetById(Guid movieId) {
            Movie movie = movieRepository.GetById(movieId);
            FillTags(movie);
            FillOtherNames(movie);

            return movie;
        }

        public IEnumerable<Movie> GetPaginated(Pagination pagination) {
            List<Movie> movies = movieRepository.GetAllPaginated(pagination).ToList();

            movies.ForEach(m => {
                m.OtherNames = movieNameRepository.GetAllByParentId(m.Id.Value);
                FillTags(m);
                FillOtherNames(m);
            });

            return movies;
        }

        private void FillTags(Movie movie) {
            movie.Tags = movieTagRepository.GetAllByParentId(movie.Id.Value);
            movie.Tags.ToList().ForEach(t => t.Tag = tagRepository.GetById(t.TagId));
        }

        private void FillOtherNames(Movie movie) {
            movie.OtherNames = movieNameRepository.GetAllByParentId(movie.Id.Value);
        }
    }
}