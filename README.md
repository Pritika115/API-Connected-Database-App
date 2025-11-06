# MAUI Fetch & Save Demo

## Overview
A simple **.NET MAUI** application demonstrating how to fetch data from a public API, save it locally in a SQLite database, and display it in the UI. This project showcases:

- Asynchronous programming with `HttpClient`.
- Repository Pattern for database operations.
- Dependency Injection.
- Local data persistence using SQLite.

## API Used
The app uses the [JSONPlaceholder](https://jsonplaceholder.typicode.com/posts) public API to fetch sample posts.

## Features
- Fetch posts from a public API.
- Save the posts to a local SQLite database.
- Retrieve posts from the database and display them in the UI.
- Clear separation of concerns with Services, Repositories, and Dependency Injection.

## How to Run
1. Clone the repository:
   ```bash
   git clone <your-repo-url>
