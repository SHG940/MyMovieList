using MyMovieList.Common.Entities;
using MyMovieList.Repository.Repositories;

namespace MyMovieList.Repository.Contracts {
    public interface IUserMovieListRepository : IRepository<UserMovieList> { }
}