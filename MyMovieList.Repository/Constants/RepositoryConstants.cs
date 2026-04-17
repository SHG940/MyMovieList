using MyMovieList.Common.Common;
using MyMovieList.Common.Entities;
using System;
using System.Collections.Generic;

namespace MyMovieList.Repository.Constants {
    /// <summary>
    /// I don't have time to implement this with database, so I let this as an idea about how I was thinking the implementation
    /// </summary>
    internal static class RepositoryConstants {
        internal const string GetAllSpNameKey = "GetAllSpName";
        internal const string GetAllByParentIdSpNameKey = "GetAllByParentIdSpName";
        internal const string GetAllPaginatedSpNameKey = "GetAllPaginatedSpName";
        internal const string GetByIdSpNameKey = "GetByIdSpName";
        internal const string InsertSpNameKey = "InsertSpName";
        internal const string UpdateSpNameKey = "UpdateSpName";
        internal const string DeleteSpNameKey = "DeleteSpName";

        private static readonly Dictionary<string, string> baseRepositorySpNames = new Dictionary<string, string> {
            { GetAllSpNameKey, "pusp_{0}_GetAll" },
            { GetAllByParentIdSpNameKey, "pusp_{0}_GetByParentId" },
            { GetAllPaginatedSpNameKey, "pusp_{0}_GetAll_Paginated" },
            { GetByIdSpNameKey, "pusp_{0}_GetById" },
            { InsertSpNameKey, "pusp_{0}_Insert" },
            { UpdateSpNameKey, "pusp_{0}_Update" },
            { DeleteSpNameKey, "pusp_{0}_Delete" }
        };

        internal static string GetSpByKey(string key, IEntity entity) {
            if (!baseRepositorySpNames.ContainsKey(key))
                throw new ArgumentException("Invalid key");

            return string.Format(baseRepositorySpNames[key], entity.GetEntityTableName());
        }
    }
}