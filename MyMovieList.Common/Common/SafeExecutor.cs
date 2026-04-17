using System;

namespace MyMovieList.Common.Common {
    public static class SafeExecutor {
        public static void Execute(Action action) {
            Execute(action, null);
        }

        public static void Execute(Action action, Action<Exception> onCatchException) {
            try {
                action();
            } catch (Exception e) {
                // TODO: Log register here
                if (!(onCatchException is null))
                    onCatchException(e);
                else
                    throw e;
            }
        }

        public static T Execute<T>(Func<T> action) {
            return Execute(action, null);
        }

        public static T Execute<T>(Func<T> action, Action<Exception> onCatchException) {
            try {
                return action();
            } catch (Exception e) {
                // TODO: Log register here
                if (!(onCatchException is null)) {
                    onCatchException(e);
                    return default;
                } else
                    throw e;
            }
        }
    }
}
