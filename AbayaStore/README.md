# AbayaStore

An ASP.NET Core MVC e-commerce web application for browsing and
purchasing abayas. The project includes product catalog management,
shopping cart and checkout, customer order history, admin tools, stock
management, and customer reviews.

## Features

### Customer

-   Browse abaya products with images, descriptions, and prices.
-   Search products, filter by category, and sort the collection.
-   Add products to the shopping cart.
-   Select product size where available.
-   Complete checkout with customer contact and delivery details.
-   View order history and order status.
-   Submit product reviews and ratings.

### Admin

-   Admin setup and login.
-   Admin dashboard with order, product, sales, pending-order, and
    completed-order statistics.
-   Add, edit, and delete products.
-   Manage orders and update order status.
-   Manage stock.
-   Review customer ratings and feedback.

## Technology Stack

-   ASP.NET Core MVC (.NET 9)
-   C#
-   Entity Framework Core
-   SQL Server
-   Razor Views
-   Bootstrap and CSS
-   Docker and Docker Compose

## Run Locally

1.  Open `AbayaStore.sln` in Visual Studio 2022.

2.  Check the connection string named `DefaultConnection` in
    `appsettings.json`.

3.  Make sure SQL Server or SQL Server LocalDB is available.

4.  Open **Tools → NuGet Package Manager → Package Manager Console**.

5.  Apply database migrations:

    ``` powershell
    Update-Database
    ```

6.  Set `AbayaStore` as the startup project and run it.

> If the project is configured with a different SQL Server instance or
> database name, use the connection string configured in your own
> environment.

## Run with Docker

The repository includes a `Dockerfile` and `docker-compose.yml`.

1.  Install and start Docker Desktop.

2.  Open PowerShell in the folder containing `docker-compose.yml`.

3.  Create a `.env` file in that same folder with a strong local SQL
    Server password:

    ``` env
    SA_PASSWORD=Use-A-Strong-Local-Password-Here
    ```

4.  Start the application and database:

    ``` powershell
    docker compose up -d --build
    ```

5.  Open the website at:

    `http://localhost:8080`

6.  Check container status:

    ``` powershell
    docker compose ps
    ```

7.  Stop the containers without deleting database data:

    ``` powershell
    docker compose down
    ```

The SQL Server data is stored in the named Docker volume
`abayastore-sql-data`. Do **not** use `docker compose down -v` if you
want to keep that database volume.

## Important Security Notes

-   Do not commit `.env` or real passwords to GitHub.
-   Keep production secrets out of source control.
-   Change any password that may have been exposed.
-   Configure secure production connection strings and HTTPS before
    public deployment.

## Project Structure

Typical ASP.NET Core MVC folders:

-   `Controllers/` --- MVC controllers and application request handling.
-   `Models/` --- entity and view models.
-   `Views/` --- Razor pages for the user interface.
-   `wwwroot/` --- static assets such as CSS, JavaScript, and product
    images.
-   `Migrations/` --- Entity Framework Core database migrations.
-   `Dockerfile` --- application container build.
-   `docker-compose.yml` --- application and SQL Server services.

## Notes

This README describes the features and setup recorded for the current
project. Exact database settings, admin credentials, and
environment-specific configuration should be maintained locally and not
published in this file.
