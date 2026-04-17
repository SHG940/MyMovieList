using MyMovieList.Business.Contracts;
using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Collections.Generic;

namespace MyMovieList.Business.Services {
    public class UserMovieService : IUserMovieService {
        private readonly IUserMovieRepository userMovieRepository;

        public UserMovieService(IUserMovieRepository userMovieRepository) {
            this.userMovieRepository = userMovieRepository;
        }

        public IEnumerable<UserMovie> GetMoviesByListId(Guid listId)
            => userMovieRepository.GetAllByParentId(listId);

        public IEnumerable<UserMovie> GetMoviesByUserId(Guid userId)
            => userMovieRepository.GetByUserId(userId);
    }
}