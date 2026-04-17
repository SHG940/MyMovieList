using MyMovieList.Business.Contracts;
using MyMovieList.Common.Dto;
using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace MyMovieList.Business.Services {
    public class UserMovieListService : IUserMovieListService {
        private readonly IUserMovieListRepository userMovieListRepository;
        private readonly IUserMovieRepository userMovieRepository;
        private readonly IMovieService movieService;

        public UserMovieListService(IUserMovieListRepository userMovieListRepository,
            IUserMovieRepository userMovieRepository, IMovieService movieService) {
            this.userMovieListRepository = userMovieListRepository;
            this.userMovieRepository = userMovieRepository;
            this.movieService = movieService;
        }

        public UserMovieList CreateList(CreateUserListRequest request) {
            UserMovieList list = new UserMovieList {
                ListName = request.ListName,
                UserId = request.UserId
            };

            Guid listId = userMovieListRepository.Insert(list);

            return userMovieListRepository.GetById(listId);
        }

        public void DeleteList(Guid userMovieListId) {
            UserMovieList list = userMovieListRepository.GetById(userMovieListId);
            IEnumerable<UserMovie> userMovies = userMovieRepository.GetAllByParentId(list.Id.Value);

            foreach (UserMovie userMovie in userMovies)
                userMovieRepository.DeleteById(userMovie.Id.Value);

            userMovieListRepository.DeleteById(list.Id.Value);
        }

        public IEnumerable<UserMovieList> GetList(Guid userId) {
            IEnumerable<UserMovieList> lists = userMovieListRepository.GetAllByParentId(userId);

            foreach (UserMovieList list in lists)
                list.Movies = userMovieRepository.GetAllByParentId(list.Id.Value);

            return lists;
        }

        public UserMovieList UpdateList(UpdateUserListRequest request) {
            UserMovieList list = new UserMovieList {
                Id = request.Id,
                ListName = request.ListName,
                UserId = request.UserId
            };

            return userMovieListRepository.Update(list);
        }

        #region [UserMovie actions]
        public UserMovie AddMovie(AddUserMovieRequest request) {
            UserMovie movie = new UserMovie {
                MovieListId = request.ListId,
                MovieId = request.MovieId,
                UserId = request.UserId
            };

            Guid movieId = userMovieRepository.Insert(movie);
            UserMovie userMovie = userMovieRepository.GetById(movieId);
            userMovie.Movie = movieService.GetById(userMovie.MovieId);

            return userMovie;
        }

        public void DeleteMovie(Guid userMovieId)
            => userMovieRepository.DeleteById(userMovieId);
        #endregion
    }
}