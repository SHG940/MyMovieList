using MyMovieList.Common.Entities;
using System;

namespace MyMovieList.Business.Contracts {
    public interface IUserService {
        Guid RegisterUser(User user);
        User Authenticate(string userName, string password);
    }
}
