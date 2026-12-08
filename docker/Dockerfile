# MySQL database for the Personal Finance Management app.
# Matches the app's connection string in MauiLivecharts2/DBtransaction.cs:
#   Server=127.0.0.1;Database=accountBook;User=root;Password=;
FROM mysql:8.4

# The app logs in as root with an empty password. This is fine for a local
# database that only listens on 127.0.0.1 (see docker-compose.yml), but do not
# expose this container to a network.
ENV MYSQL_ALLOW_EMPTY_PASSWORD=yes \
    MYSQL_DATABASE=accountBook

# Creates the `transaction` table on first start.
COPY init.sql /docker-entrypoint-initdb.d/01-init.sql
