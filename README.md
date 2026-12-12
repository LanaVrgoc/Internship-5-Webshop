# Internship-5-Webshop


A C# console application for managing a webshop: view and add products, and create and track orders, applying the OOP principles from the course. Data is kept in memory (lists) and the app does not connect to any database.

The repository also contains a PostgreSQL schema matching the application's classes: 'product', 'customer', 'orders' and 'order_items', with enums for categories and order statuses. It includes queries for order totals and top-selling products, a trigger that decreases stock when an order item is inserted, a function for a customer's total spending, and optimized queries with indexes. The answers to the questions on indexes, transactions and VACUUM are in odgovori.txt.
