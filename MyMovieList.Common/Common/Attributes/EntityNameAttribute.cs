using System;

namespace MyMovieList.Common.Common.Attributes {
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class EntityNameAttribute: Attribute {
        private string tableName;

        public EntityNameAttribute(string tableName) {
            this.tableName = tableName;
        }

        public string TableName {
            get {
                return tableName;
            }
        }
    }
}