using MyMovieList.Common.Dto;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Business.Contracts {
    public interface IUserMovieListService {
        UserMovieList CreateList(CreateUserListRequest request);
        UserMovieList UpdateList(UpdateUserListRequest request);
        void DeleteList(Guid userMovieListId);
        IEnumerable<UserMovieList> GetList(Guid userId);

        #region [UserMovie actions]
        UserMovie AddMovie(AddUserMovieRequest request);
        void DeleteMovie(Guid userMovieId);
        #endregion
    }
}