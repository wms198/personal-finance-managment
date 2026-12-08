-- Runs once, the first time the container starts with an empty data volume.
-- The database itself (accountBook) is created from MYSQL_DATABASE.

USE accountBook;

CREATE TABLE IF NOT EXISTS `transaction` (
    id       INT AUTO_INCREMENT PRIMARY KEY,
    category VARCHAR(50)    NOT NULL,
    value    DECIMAL(10, 2) NOT NULL,  -- positive = income, negative = expense
    date     DATE           NOT NULL,
    imageUrl VARCHAR(100)
);
