using MyMovieList.Common.Common.Attributes;
using MyMovieList.Common.Entities;
using System;
using System.Linq;

namespace MyMovieList.Common.Common {
    public static class EntityUtils {
        public static string GetEntityTableName<T>(this T entity) where T: IEntity {
            Type entityType = entity.GetType();
            Attribute[] attributes = Attribute.GetCustomAttributes(entityType, typeof(EntityNameAttribute));
            EntityNameAttribute entityName = attributes.FirstOrDefault() as EntityNameAttribute;

            return entityName?.TableName ?? entityType.Name;
        }
    }
}