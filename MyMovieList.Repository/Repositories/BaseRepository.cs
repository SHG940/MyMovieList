using MyMovieList.Common.Common.Pagination;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository.Repositories {
    public abstract class BaseRepository<T> : IRepository<T> where T : IEntity {
        public IEnumerable<T> GetAll() {
            return DataContainer<T>.Get();
        }

        public abstract IEnumerable<T> GetAllByParentId(Guid parentId);

        public IEnumerable<T> GetAllPaginated(Pagination pagination) {
            int currentEntry = (pagination.CurrentPage - 1) * pagination.PageSize;

            if (currentEntry < 0)
                currentEntry = 0;

            return GetAll()
                .Skip(currentEntry)
                .Take(pagination.PageSize);
        }

        public T GetById(Guid id) {
            return GetAll().FirstOrDefault(e => e.Id.Equals(id));
        }

        public Guid Insert(T entity) {

            if (entity.Id != default)
                throw new InvalidOperationException("Can't insert entity with already created Id");

            entity.Id = Guid.NewGuid();
            DataContainer<T>.Append(entity);

            return entity.Id.Value;
        }

        public T Update(T entity) {
            DeleteById(entity.Id.Value);
            DataContainer<T>.Append(entity);

            return entity;
        }

        public void DeleteById(Guid id) {
            // For any reason Remove and RemoveAll do not work getting the instance of the object, so I had to use this strategy
            List<T> nonRemoved = DataContainer<T>.Get().Where(e => !e.Id.Value.Equals(id)).ToList();
            DataContainer<T>.Replace(nonRemoved);
        }
    }
}