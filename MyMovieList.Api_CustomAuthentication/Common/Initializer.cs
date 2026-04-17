using MyMovieList.Repository;

namespace MyMovieList.Api_CustomAuthentication.Common {
    public static class Initializer {
        public static void InitializeData() => DataPopulator.PopulteData();
    }
}