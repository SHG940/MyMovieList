using MyMovieList.Common.Common.Pagination;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Repositories {
    public interface IRepository<T> where T: IEntity {
        IEnumerable<T> GetAll();
        IEnumerable<T> GetAllByParentId(Guid parentId);
        IEnumerable<T> GetAllPaginated(Pagination pagination); // I don't have time to think about sorting too
        T GetById(Guid id);
        Guid Insert(T entity);
        T Update(T entity);
        void DeleteById(Guid id);
    }
}