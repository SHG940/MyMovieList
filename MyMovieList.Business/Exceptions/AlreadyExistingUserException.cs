using System;

namespace MyMovieList.Business.Exceptions {
    public class AlreadyExistingUserException : ApplicationException {
        public AlreadyExistingUserException(string message) : base(message) { }
    }
}