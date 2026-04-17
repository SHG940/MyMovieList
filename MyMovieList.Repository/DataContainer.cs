using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyMovieList.Repository {
    /// <summary>
    /// I don't have time to create database project, design tables, SPs... So I implemented this custom data container just for this
    /// </summary>
    internal static class DataContainer<T> where T : IEntity {
        private static readonly Dictionary<Type, List<IEntity>> data = new Dictionary<Type, List<IEntity>>();

        private static void ValidateExists(Type entityType) {
            if (!data.ContainsKey(entityType))
                data.Add(entityType, new List<IEntity>());
        }

        internal static List<T> Get() {
            ValidateExists(typeof(T));

            List<IEntity> entities = data[typeof(T)];
            List<T> newList = entities.Select(e => (T)e).ToList(); // Map element by element, all at the same time returns null

            return newList;
        }

        internal static void Append(T entity) {
            Type entityType = entity.GetType();
            ValidateExists(entityType);
            data[entityType].Add(entity);
        }

        internal static void Replace(List<T> entities) {
            Type entityType = typeof(T);
            ValidateExists(entityType);
            List<IEntity> newEntries = entities.Select(e => e as IEntity).ToList();

            data[entityType] = newEntries;
        }
    }
}