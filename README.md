## Fuck it



On the follwing project I created a small group of APIs to manage your own lists of movies

Authentication is based on basic authentication, this basic authentication could be change by Bearer or OAuth with some changes, the data loads automatically on RAM, the implementation
was also thinked as database related, with that the whole implementation could be made as async.

On the api project it is added swagger in order to make easier to test, and document.
There are some public api actions such as user creation and general movies list

In order to start using the API you must: (No need to create database)

1. Start the application
2. Create an user with the https://localhost:44336/api/user/register api
3. On the next requests you will need to add basic auth with the user and password introduced on the previous api call
4. List, create, delete and rename your list with the APIs:
	List: https://localhost:44336/api/mymovielist [Get]
	Create: https://localhost:44336/api/mymovielist [Post]
	Delete: https://localhost:44336/api/mymovielist/{listId} [Delete]
	Rename: https://localhost:44336/api/mymovielist [Put]

5. Add and remove movies to created list on previous step:
	AddMovie: https://localhost:44336/api/mymovielist/addmovie [Post]
	RemoveMovie: https://localhost:44336/api/mymovielist/removemovie/{userMovieId}

This is not a complete implementation, so you will be able to the same movie twice and so on.